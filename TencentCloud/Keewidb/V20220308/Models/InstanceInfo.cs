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

namespace TencentCloud.Keewidb.V20220308.Models
{
    using System.Collections.Generic;

    public class InstanceInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>实例 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>用户的Appid。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Appid")]
        public long? Appid{ get; set; }

        /// <summary>
        /// <p>项目 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public long? ProjectId{ get; set; }

        /// <summary>
        /// <p>地域ID。<ul><li>1：广州。</li><li>4：上海。</li><li>8：北京。</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionId")]
        public long? RegionId{ get; set; }

        /// <summary>
        /// <p>可用区 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public long? ZoneId{ get; set; }

        /// <summary>
        /// <p>VPC 网络 ID， 如：75101。该参数当前暂保留，可忽略。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public long? VpcId{ get; set; }

        /// <summary>
        /// <p>实例当前状态。<ul><li>0：待初始化。</li><li>1：实例在流程中。</li><li>2：实例运行中。</li><li>-2：实例已隔离。</li><li>-3：实例待删除。</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>VPC 网络下子网 ID， 如：46315。该参数当前暂保留，可忽略。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public long? SubnetId{ get; set; }

        /// <summary>
        /// <p>实例 VIP。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WanIp")]
        public string WanIp{ get; set; }

        /// <summary>
        /// <p>实例端口号。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public long? Port{ get; set; }

        /// <summary>
        /// <p>实例创建时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Createtime")]
        public string Createtime{ get; set; }

        /// <summary>
        /// <p>实例持久内存总容量大小，单位：MB。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Size")]
        public float? Size{ get; set; }

        /// <summary>
        /// <p>实例类型。</p><p>枚举值：</p><ul><li>11： 存储版标准架构。</li><li>12： 存储版集群架构。</li><li>13： 极速版标准架构。</li><li>14： 极速版集群架构。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// <p>实例是否设置自动续费标识。<ul><li>1：设置自动续费。</li><li>0：未设置自动续费。</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRenewFlag")]
        public long? AutoRenewFlag{ get; set; }

        /// <summary>
        /// <p>实例到期时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeadlineTime")]
        public string DeadlineTime{ get; set; }

        /// <summary>
        /// <p>存储引擎。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Engine")]
        public string Engine{ get; set; }

        /// <summary>
        /// <p>产品类型。<ul><li>standalone ：标准版。</li><li>cluster ：集群版。</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductType")]
        public string ProductType{ get; set; }

        /// <summary>
        /// <p>VPC 网络 ID， 如：vpc-fk33jsf4****。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniqVpcId")]
        public string UniqVpcId{ get; set; }

        /// <summary>
        /// <p>VPC 网络下子网 ID，如：subnet-fd3j6l3****。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniqSubnetId")]
        public string UniqSubnetId{ get; set; }

        /// <summary>
        /// <p>计费模式。<ul><li>0：按量计费。</li><li>1：包年包月。</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingMode")]
        public long? BillingMode{ get; set; }

        /// <summary>
        /// <p>实例运行状态描述：如”实例运行中“。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceTitle")]
        public string InstanceTitle{ get; set; }

        /// <summary>
        /// <p>计划下线时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OfflineTime")]
        public string OfflineTime{ get; set; }

        /// <summary>
        /// <p>流程中的实例，返回子状态。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubStatus")]
        public long? SubStatus{ get; set; }

        /// <summary>
        /// <p>反亲和性标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public string[] Tags{ get; set; }

        /// <summary>
        /// <p>分片大小。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RedisShardSize")]
        public long? RedisShardSize{ get; set; }

        /// <summary>
        /// <p>分片数量。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RedisShardNum")]
        public long? RedisShardNum{ get; set; }

        /// <summary>
        /// <p>副本数量。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RedisReplicasNum")]
        public long? RedisReplicasNum{ get; set; }

        /// <summary>
        /// <p>计费 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceId")]
        public long? PriceId{ get; set; }

        /// <summary>
        /// <p>隔离时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloseTime")]
        public string CloseTime{ get; set; }

        /// <summary>
        /// <p>从节点读取权重。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SlaveReadWeight")]
        public long? SlaveReadWeight{ get; set; }

        /// <summary>
        /// <p>实例关联的标签信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceTags")]
        public InstanceTagInfo[] InstanceTags{ get; set; }

        /// <summary>
        /// <p>项目名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectName")]
        public string ProjectName{ get; set; }

        /// <summary>
        /// <p>是否为免密实例；<ul><li>true：免密实例。</li><li>false：非免密实例。</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoAuth")]
        public bool? NoAuth{ get; set; }

        /// <summary>
        /// <p>客户端连接数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientLimit")]
        public long? ClientLimit{ get; set; }

        /// <summary>
        /// <p>DTS状态（内部参数，用户可忽略）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DtsStatus")]
        public long? DtsStatus{ get; set; }

        /// <summary>
        /// <p>分片带宽上限，单位 MB。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetLimit")]
        public long? NetLimit{ get; set; }

        /// <summary>
        /// <p>免密实例标识（内部参数，用户可忽略）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PasswordFree")]
        public long? PasswordFree{ get; set; }

        /// <summary>
        /// <p>实例只读标识（内部参数，用户可忽略）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadOnly")]
        public long? ReadOnly{ get; set; }

        /// <summary>
        /// <p>内部参数，用户可忽略。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vip6")]
        public string Vip6{ get; set; }

        /// <summary>
        /// <p>内部参数，用户可忽略。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemainBandwidthDuration")]
        public string RemainBandwidthDuration{ get; set; }

        /// <summary>
        /// <p>实例的磁盘容量大小。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskSize")]
        public long? DiskSize{ get; set; }

        /// <summary>
        /// <p>监控版本。<ul><li>1m：分钟粒度监控。</li><li>5s：5秒粒度监控。</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonitorVersion")]
        public string MonitorVersion{ get; set; }

        /// <summary>
        /// <p>客户端最大连接数可设置的最小值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientLimitMin")]
        public long? ClientLimitMin{ get; set; }

        /// <summary>
        /// <p>客户端最大连接数可设置的最大值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientLimitMax")]
        public long? ClientLimitMax{ get; set; }

        /// <summary>
        /// <p>实例的节点详细信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeSet")]
        public NodeInfo[] NodeSet{ get; set; }

        /// <summary>
        /// <p>实例所在的地域信息，比如ap-guangzhou。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>实例内存容量，单位：GB。KeeWiDB 内存容量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineMemory")]
        public long? MachineMemory{ get; set; }

        /// <summary>
        /// <p>单分片磁盘大小，单位：MB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskShardSize")]
        public long? DiskShardSize{ get; set; }

        /// <summary>
        /// <p>分片数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskShardNum")]
        public long? DiskShardNum{ get; set; }

        /// <summary>
        /// <p>副本数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskReplicasNum")]
        public long? DiskReplicasNum{ get; set; }

        /// <summary>
        /// <p>数据压缩开关。<ul><li>ON：开启。</li><li>OFF：关闭。</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Compression")]
        public string Compression{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Appid", this.Appid);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "RegionId", this.RegionId);
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "WanIp", this.WanIp);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "Createtime", this.Createtime);
            this.SetParamSimple(map, prefix + "Size", this.Size);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "AutoRenewFlag", this.AutoRenewFlag);
            this.SetParamSimple(map, prefix + "DeadlineTime", this.DeadlineTime);
            this.SetParamSimple(map, prefix + "Engine", this.Engine);
            this.SetParamSimple(map, prefix + "ProductType", this.ProductType);
            this.SetParamSimple(map, prefix + "UniqVpcId", this.UniqVpcId);
            this.SetParamSimple(map, prefix + "UniqSubnetId", this.UniqSubnetId);
            this.SetParamSimple(map, prefix + "BillingMode", this.BillingMode);
            this.SetParamSimple(map, prefix + "InstanceTitle", this.InstanceTitle);
            this.SetParamSimple(map, prefix + "OfflineTime", this.OfflineTime);
            this.SetParamSimple(map, prefix + "SubStatus", this.SubStatus);
            this.SetParamArraySimple(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "RedisShardSize", this.RedisShardSize);
            this.SetParamSimple(map, prefix + "RedisShardNum", this.RedisShardNum);
            this.SetParamSimple(map, prefix + "RedisReplicasNum", this.RedisReplicasNum);
            this.SetParamSimple(map, prefix + "PriceId", this.PriceId);
            this.SetParamSimple(map, prefix + "CloseTime", this.CloseTime);
            this.SetParamSimple(map, prefix + "SlaveReadWeight", this.SlaveReadWeight);
            this.SetParamArrayObj(map, prefix + "InstanceTags.", this.InstanceTags);
            this.SetParamSimple(map, prefix + "ProjectName", this.ProjectName);
            this.SetParamSimple(map, prefix + "NoAuth", this.NoAuth);
            this.SetParamSimple(map, prefix + "ClientLimit", this.ClientLimit);
            this.SetParamSimple(map, prefix + "DtsStatus", this.DtsStatus);
            this.SetParamSimple(map, prefix + "NetLimit", this.NetLimit);
            this.SetParamSimple(map, prefix + "PasswordFree", this.PasswordFree);
            this.SetParamSimple(map, prefix + "ReadOnly", this.ReadOnly);
            this.SetParamSimple(map, prefix + "Vip6", this.Vip6);
            this.SetParamSimple(map, prefix + "RemainBandwidthDuration", this.RemainBandwidthDuration);
            this.SetParamSimple(map, prefix + "DiskSize", this.DiskSize);
            this.SetParamSimple(map, prefix + "MonitorVersion", this.MonitorVersion);
            this.SetParamSimple(map, prefix + "ClientLimitMin", this.ClientLimitMin);
            this.SetParamSimple(map, prefix + "ClientLimitMax", this.ClientLimitMax);
            this.SetParamArrayObj(map, prefix + "NodeSet.", this.NodeSet);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "MachineMemory", this.MachineMemory);
            this.SetParamSimple(map, prefix + "DiskShardSize", this.DiskShardSize);
            this.SetParamSimple(map, prefix + "DiskShardNum", this.DiskShardNum);
            this.SetParamSimple(map, prefix + "DiskReplicasNum", this.DiskReplicasNum);
            this.SetParamSimple(map, prefix + "Compression", this.Compression);
        }
    }
}

