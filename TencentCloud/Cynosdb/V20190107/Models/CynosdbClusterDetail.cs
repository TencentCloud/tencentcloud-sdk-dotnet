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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class CynosdbClusterDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>集群名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }

        /// <summary>
        /// <p>地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>集群主可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// <p>物理可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhysicalZone")]
        public string PhysicalZone{ get; set; }

        /// <summary>
        /// <p>状态，支持的值如下：</p><ul><li>creating：创建中</li><li>running：运行中</li><li>isolating：隔离中</li><li>isolated：已隔离</li><li>activating：从回收站重新恢复</li><li>offlining：下线中</li><li>offlined：已下线</li><li>deleting：删除中</li><li>deleted：已删除</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>状态描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusDesc")]
        public string StatusDesc{ get; set; }

        /// <summary>
        /// <p>当Db类型为SERVERLESS时，serverless集群状态，可选值:<br>resume<br>resuming<br>pause<br>pausing</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerlessStatus")]
        public string ServerlessStatus{ get; set; }

        /// <summary>
        /// <p>存储Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageId")]
        public string StorageId{ get; set; }

        /// <summary>
        /// <p>存储大小，单位为G</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Storage")]
        public long? Storage{ get; set; }

        /// <summary>
        /// <p>最大存储规格，单位为G</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxStorageSize")]
        public long? MaxStorageSize{ get; set; }

        /// <summary>
        /// <p>最小存储规格，单位为G</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinStorageSize")]
        public long? MinStorageSize{ get; set; }

        /// <summary>
        /// <p>存储付费类型，1为包年包月，0为按量计费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StoragePayMode")]
        public long? StoragePayMode{ get; set; }

        /// <summary>
        /// <p>VPC名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcName")]
        public string VpcName{ get; set; }

        /// <summary>
        /// <p>vpc唯一id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>子网名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetName")]
        public string SubnetName{ get; set; }

        /// <summary>
        /// <p>子网ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>字符集</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Charset")]
        public string Charset{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>数据库类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbType")]
        public string DbType{ get; set; }

        /// <summary>
        /// <p>Db类型：<li>NORMAL</li><li>SERVERLESS</li></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbMode")]
        public string DbMode{ get; set; }

        /// <summary>
        /// <p>数据库版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbVersion")]
        public string DbVersion{ get; set; }

        /// <summary>
        /// <p>存储空间上限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageLimit")]
        public long? StorageLimit{ get; set; }

        /// <summary>
        /// <p>使用容量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedStorage")]
        public long? UsedStorage{ get; set; }

        /// <summary>
        /// <p>vip地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vip")]
        public string Vip{ get; set; }

        /// <summary>
        /// <p>vport端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vport")]
        public long? Vport{ get; set; }

        /// <summary>
        /// <p>集群只读实例的vip地址和vport端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoAddr")]
        public Addr[] RoAddr{ get; set; }

        /// <summary>
        /// <p>集群支持的功能</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ability")]
        public Ability Ability{ get; set; }

        /// <summary>
        /// <p>cynos版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CynosVersion")]
        public string CynosVersion{ get; set; }

        /// <summary>
        /// <p>商业类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessType")]
        public string BusinessType{ get; set; }

        /// <summary>
        /// <p>是否有从可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasSlaveZone")]
        public string HasSlaveZone{ get; set; }

        /// <summary>
        /// <p>是否冻结</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsFreeze")]
        public string IsFreeze{ get; set; }

        /// <summary>
        /// <p>任务列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tasks")]
        public ObjectTask[] Tasks{ get; set; }

        /// <summary>
        /// <p>读写实例当前所在可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterZone")]
        public string MasterZone{ get; set; }

        /// <summary>
        /// <p>从可用区列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SlaveZones")]
        public string[] SlaveZones{ get; set; }

        /// <summary>
        /// <p>实例信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceSet")]
        public ClusterInstanceDetail[] InstanceSet{ get; set; }

        /// <summary>
        /// <p>付费模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public long? PayMode{ get; set; }

        /// <summary>
        /// <p>到期时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodEndTime")]
        public string PeriodEndTime{ get; set; }

        /// <summary>
        /// <p>项目id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectID")]
        public long? ProjectID{ get; set; }

        /// <summary>
        /// <p>实例绑定的tag数组信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceTags")]
        public Tag[] ResourceTags{ get; set; }

        /// <summary>
        /// <p>Proxy状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyStatus")]
        public string ProxyStatus{ get; set; }

        /// <summary>
        /// <p>binlog开关，可选值：ON, OFF</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogBin")]
        public string LogBin{ get; set; }

        /// <summary>
        /// <p>是否跳过交易</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSkipTrade")]
        public string IsSkipTrade{ get; set; }

        /// <summary>
        /// <p>pitr类型，可选值：normal, redo_pitr</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PitrType")]
        public string PitrType{ get; set; }

        /// <summary>
        /// <p>是否打开密码复杂度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsOpenPasswordComplexity")]
        public string IsOpenPasswordComplexity{ get; set; }

        /// <summary>
        /// <p>网络类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkStatus")]
        public string NetworkStatus{ get; set; }

        /// <summary>
        /// <p>集群绑定的资源包信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourcePackages")]
        public ResourcePackage[] ResourcePackages{ get; set; }

        /// <summary>
        /// <p>自动续费标识，1为自动续费，0为到期不续</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenewFlag")]
        public long? RenewFlag{ get; set; }

        /// <summary>
        /// <p>节点网络类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkType")]
        public string NetworkType{ get; set; }

        /// <summary>
        /// <p>备可用区属性</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SlaveZoneAttr")]
        public SlaveZoneAttrItem[] SlaveZoneAttr{ get; set; }

        /// <summary>
        /// <p>版本标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CynosVersionTag")]
        public string CynosVersionTag{ get; set; }

        /// <summary>
        /// <p>全球数据库网络唯一标识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GdnId")]
        public string GdnId{ get; set; }

        /// <summary>
        /// <p>集群在全球数据网络中的角色。<br>主集群- primary<br>从集群 - standby<br>如为空，该字段无效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GdnRole")]
        public string GdnRole{ get; set; }

        /// <summary>
        /// <p>二级存储使用量，单位：G</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedArchiveStorage")]
        public long? UsedArchiveStorage{ get; set; }

        /// <summary>
        /// <p>归档状态，枚举值<li>normal:正常</li><li>archiving:归档中</li><li>resuming:恢复中</li><li>archived :已归档</li></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ArchiveStatus")]
        public string ArchiveStatus{ get; set; }

        /// <summary>
        /// <p>归档进度，百分比。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ArchiveProgress")]
        public long? ArchiveProgress{ get; set; }

        /// <summary>
        /// <p>集群级别。例如 P0, P1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterLevel")]
        public string ClusterLevel{ get; set; }

        /// <summary>
        /// <p>是否开启透明加密</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsOpenTDE")]
        public bool? IsOpenTDE{ get; set; }

        /// <summary>
        /// <p>实例当前所在可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealZone")]
        public string RealZone{ get; set; }

        /// <summary>
        /// <p>超限开启状态</p><p>枚举值：</p><ul><li>yes： 超限开启</li><li>no： 超限关闭</li></ul><p>默认值：no</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageOverUse")]
        public string StorageOverUse{ get; set; }

        /// <summary>
        /// <p>自动扩容开启状态</p><p>枚举值：</p><ul><li>yes： 已开启</li><li>no： 关闭</li></ul><p>默认值：no</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageAutoExpand")]
        public string StorageAutoExpand{ get; set; }

        /// <summary>
        /// <p>是否在秒级回档链路中</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsInInstantRollbackChain")]
        public bool? IsInInstantRollbackChain{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "PhysicalZone", this.PhysicalZone);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "StatusDesc", this.StatusDesc);
            this.SetParamSimple(map, prefix + "ServerlessStatus", this.ServerlessStatus);
            this.SetParamSimple(map, prefix + "StorageId", this.StorageId);
            this.SetParamSimple(map, prefix + "Storage", this.Storage);
            this.SetParamSimple(map, prefix + "MaxStorageSize", this.MaxStorageSize);
            this.SetParamSimple(map, prefix + "MinStorageSize", this.MinStorageSize);
            this.SetParamSimple(map, prefix + "StoragePayMode", this.StoragePayMode);
            this.SetParamSimple(map, prefix + "VpcName", this.VpcName);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetName", this.SubnetName);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "Charset", this.Charset);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "DbType", this.DbType);
            this.SetParamSimple(map, prefix + "DbMode", this.DbMode);
            this.SetParamSimple(map, prefix + "DbVersion", this.DbVersion);
            this.SetParamSimple(map, prefix + "StorageLimit", this.StorageLimit);
            this.SetParamSimple(map, prefix + "UsedStorage", this.UsedStorage);
            this.SetParamSimple(map, prefix + "Vip", this.Vip);
            this.SetParamSimple(map, prefix + "Vport", this.Vport);
            this.SetParamArrayObj(map, prefix + "RoAddr.", this.RoAddr);
            this.SetParamObj(map, prefix + "Ability.", this.Ability);
            this.SetParamSimple(map, prefix + "CynosVersion", this.CynosVersion);
            this.SetParamSimple(map, prefix + "BusinessType", this.BusinessType);
            this.SetParamSimple(map, prefix + "HasSlaveZone", this.HasSlaveZone);
            this.SetParamSimple(map, prefix + "IsFreeze", this.IsFreeze);
            this.SetParamArrayObj(map, prefix + "Tasks.", this.Tasks);
            this.SetParamSimple(map, prefix + "MasterZone", this.MasterZone);
            this.SetParamArraySimple(map, prefix + "SlaveZones.", this.SlaveZones);
            this.SetParamArrayObj(map, prefix + "InstanceSet.", this.InstanceSet);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "PeriodEndTime", this.PeriodEndTime);
            this.SetParamSimple(map, prefix + "ProjectID", this.ProjectID);
            this.SetParamArrayObj(map, prefix + "ResourceTags.", this.ResourceTags);
            this.SetParamSimple(map, prefix + "ProxyStatus", this.ProxyStatus);
            this.SetParamSimple(map, prefix + "LogBin", this.LogBin);
            this.SetParamSimple(map, prefix + "IsSkipTrade", this.IsSkipTrade);
            this.SetParamSimple(map, prefix + "PitrType", this.PitrType);
            this.SetParamSimple(map, prefix + "IsOpenPasswordComplexity", this.IsOpenPasswordComplexity);
            this.SetParamSimple(map, prefix + "NetworkStatus", this.NetworkStatus);
            this.SetParamArrayObj(map, prefix + "ResourcePackages.", this.ResourcePackages);
            this.SetParamSimple(map, prefix + "RenewFlag", this.RenewFlag);
            this.SetParamSimple(map, prefix + "NetworkType", this.NetworkType);
            this.SetParamArrayObj(map, prefix + "SlaveZoneAttr.", this.SlaveZoneAttr);
            this.SetParamSimple(map, prefix + "CynosVersionTag", this.CynosVersionTag);
            this.SetParamSimple(map, prefix + "GdnId", this.GdnId);
            this.SetParamSimple(map, prefix + "GdnRole", this.GdnRole);
            this.SetParamSimple(map, prefix + "UsedArchiveStorage", this.UsedArchiveStorage);
            this.SetParamSimple(map, prefix + "ArchiveStatus", this.ArchiveStatus);
            this.SetParamSimple(map, prefix + "ArchiveProgress", this.ArchiveProgress);
            this.SetParamSimple(map, prefix + "ClusterLevel", this.ClusterLevel);
            this.SetParamSimple(map, prefix + "IsOpenTDE", this.IsOpenTDE);
            this.SetParamSimple(map, prefix + "RealZone", this.RealZone);
            this.SetParamSimple(map, prefix + "StorageOverUse", this.StorageOverUse);
            this.SetParamSimple(map, prefix + "StorageAutoExpand", this.StorageAutoExpand);
            this.SetParamSimple(map, prefix + "IsInInstantRollbackChain", this.IsInInstantRollbackChain);
        }
    }
}

