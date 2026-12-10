/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Cdb.V20170320.Models
{
    using System.Collections.Generic;

    public class CreateCloneInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>克隆源实例 ID。可通过 <a href="https://cloud.tencent.com/document/api/236/15872">DescribeDBInstances</a> 接口获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>如果需要克隆实例回档到指定时间，则指定该值。时间格式为：yyyy-mm-dd hh:mm:ss。<br>说明：此参数和 SpecifiedBackupId 参数需要2选1进行设置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecifiedRollbackTime")]
        public string SpecifiedRollbackTime{ get; set; }

        /// <summary>
        /// <p>如果需要克隆实例回档到指定备份集，则指定该值为备份文件的 Id。请使用 <a href="/document/api/236/15842">查询数据备份文件列表</a>。</p><p>如果是克隆双节点、三节点、四节点实例，备份文件为物理备份，如果是克隆单节点、云盘版实例，备份文件为快照备份。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecifiedBackupId")]
        public long? SpecifiedBackupId{ get; set; }

        /// <summary>
        /// <p>私有网络 ID，请使用 <a href="/document/api/215/15778">查询私有网络列表</a>。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniqVpcId")]
        public string UniqVpcId{ get; set; }

        /// <summary>
        /// <p>私有网络下的子网 ID，如果设置了 UniqVpcId，则 UniqSubnetId 必填，请使用 <a href="/document/api/215/15784">查询子网列表</a>。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniqSubnetId")]
        public string UniqSubnetId{ get; set; }

        /// <summary>
        /// <p>实例内存大小，单位：MB，需要不低于克隆源实例，默认和源实例相同。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public long? Memory{ get; set; }

        /// <summary>
        /// <p>实例硬盘大小，单位：GB，需要不低于克隆源实例，默认和源实例相同。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Volume")]
        public long? Volume{ get; set; }

        /// <summary>
        /// <p>新产生的克隆实例名称。支持输入最大60个字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>安全组参数，可使用 <a href="https://cloud.tencent.com/document/api/236/15850">查询项目安全组信息</a> 接口查询某个项目的安全组详情。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroup")]
        public string[] SecurityGroup{ get; set; }

        /// <summary>
        /// <p>实例标签信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceTags")]
        public TagInfo[] ResourceTags{ get; set; }

        /// <summary>
        /// <p>实例Cpu核数，需要不低于克隆源实例，默认和源实例相同。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public long? Cpu{ get; set; }

        /// <summary>
        /// <p>数据复制方式，默认为 0，支持值包括：0 - 表示异步复制，1 - 表示半同步复制，2 - 表示强同步复制。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectMode")]
        public long? ProtectMode{ get; set; }

        /// <summary>
        /// <p>多可用区域，默认为 0，支持值包括：0 - 表示单可用区，1 - 表示多可用区。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployMode")]
        public long? DeployMode{ get; set; }

        /// <summary>
        /// <p>新产生的克隆实例备库 1 的可用区信息，默认同源实例 Zone 的值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SlaveZone")]
        public string SlaveZone{ get; set; }

        /// <summary>
        /// <p>备库 2 的可用区信息，默认为空，克隆强同步主实例时可指定该参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupZone")]
        public string BackupZone{ get; set; }

        /// <summary>
        /// <p>克隆实例类型。支持值包括：&quot;UNIVERSAL&quot; - 通用型实例，&quot;EXCLUSIVE&quot; - 独享型实例，&quot;CLOUD_NATIVE_CLUSTER&quot; - 云盘版标准型，&quot;CLOUD_NATIVE_CLUSTER_EXCLUSIVE&quot; - 云盘版加强型。不指定则默认为通用型。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceType")]
        public string DeviceType{ get; set; }

        /// <summary>
        /// <p>新克隆实例节点数。</p><p>如果需要克隆出三节点实例，请将该值设置为3，或指定 BackupZone 参数；如果需要克隆出双节点实例，请将该值设置为2，默认克隆出双节点实例；如果需要克隆出四节点实例，请将该值设置为4，或指定 FourthZone 参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceNodes")]
        public long? InstanceNodes{ get; set; }

        /// <summary>
        /// <p>置放群组 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployGroupId")]
        public string DeployGroupId{ get; set; }

        /// <summary>
        /// <p>是否只预检此次请求。true：发送检查请求，不会创建实例。检查项包括是否填写了必需参数，请求格式，业务限制等。如果检查不通过，则返回对应错误码；如果检查通过，则返回RequestId.默认为false：发送正常请求，通过检查后直接创建实例。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DryRun")]
        public bool? DryRun{ get; set; }

        /// <summary>
        /// <p>金融围拢 ID 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CageId")]
        public string CageId{ get; set; }

        /// <summary>
        /// <p>项目ID，默认项目ID0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public ulong? ProjectId{ get; set; }

        /// <summary>
        /// <p>付费类型，PRE_PAID：包年包月，USED_PAID：按量计费。默认为按量计费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayType")]
        public string PayType{ get; set; }

        /// <summary>
        /// <p>实例时长，PayType为PRE_PAID时必传，单位：月，可选值包括 [1,2,3,4,5,6,7,8,9,10,11,12,24,36]。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Period")]
        public long? Period{ get; set; }

        /// <summary>
        /// <p>云盘版节点拓扑配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterTopology")]
        public ClusterTopology ClusterTopology{ get; set; }

        /// <summary>
        /// <p>原实例所在地域名，当传入异地备份时为必选项，例：ap-guangzhou</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcRegion")]
        public string SrcRegion{ get; set; }

        /// <summary>
        /// <p>异地数据备份id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecifiedSubBackupId")]
        public long? SpecifiedSubBackupId{ get; set; }

        /// <summary>
        /// <p>新产生的克隆实例主库的可用区信息，默认同源实例 Zone 的值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterZone")]
        [System.Obsolete]
        public string MasterZone{ get; set; }

        /// <summary>
        /// <p>新产生的克隆实例主库的可用区信息，默认同源实例 Zone 的值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// <p>备库 3 的可用区信息，默认为空，购买四节点主实例时可指定该参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FourthZone")]
        public string FourthZone{ get; set; }

        /// <summary>
        /// <p>是否使用最新小版本号进行克隆。</p><p>枚举值：</p><ul><li>1： 是</li><li>0： 否</li></ul><p>默认值：0</p><p>默认和源实例的小版本号对齐</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseLatestMinorVersion")]
        public long? UseLatestMinorVersion{ get; set; }

        /// <summary>
        /// <p>支持半同步自定义降级</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SemiSyncAutoDegrade")]
        public bool? SemiSyncAutoDegrade{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "SpecifiedRollbackTime", this.SpecifiedRollbackTime);
            this.SetParamSimple(map, prefix + "SpecifiedBackupId", this.SpecifiedBackupId);
            this.SetParamSimple(map, prefix + "UniqVpcId", this.UniqVpcId);
            this.SetParamSimple(map, prefix + "UniqSubnetId", this.UniqSubnetId);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "Volume", this.Volume);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamArraySimple(map, prefix + "SecurityGroup.", this.SecurityGroup);
            this.SetParamArrayObj(map, prefix + "ResourceTags.", this.ResourceTags);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "ProtectMode", this.ProtectMode);
            this.SetParamSimple(map, prefix + "DeployMode", this.DeployMode);
            this.SetParamSimple(map, prefix + "SlaveZone", this.SlaveZone);
            this.SetParamSimple(map, prefix + "BackupZone", this.BackupZone);
            this.SetParamSimple(map, prefix + "DeviceType", this.DeviceType);
            this.SetParamSimple(map, prefix + "InstanceNodes", this.InstanceNodes);
            this.SetParamSimple(map, prefix + "DeployGroupId", this.DeployGroupId);
            this.SetParamSimple(map, prefix + "DryRun", this.DryRun);
            this.SetParamSimple(map, prefix + "CageId", this.CageId);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "PayType", this.PayType);
            this.SetParamSimple(map, prefix + "Period", this.Period);
            this.SetParamObj(map, prefix + "ClusterTopology.", this.ClusterTopology);
            this.SetParamSimple(map, prefix + "SrcRegion", this.SrcRegion);
            this.SetParamSimple(map, prefix + "SpecifiedSubBackupId", this.SpecifiedSubBackupId);
            this.SetParamSimple(map, prefix + "MasterZone", this.MasterZone);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "FourthZone", this.FourthZone);
            this.SetParamSimple(map, prefix + "UseLatestMinorVersion", this.UseLatestMinorVersion);
            this.SetParamSimple(map, prefix + "SemiSyncAutoDegrade", this.SemiSyncAutoDegrade);
        }
    }
}

