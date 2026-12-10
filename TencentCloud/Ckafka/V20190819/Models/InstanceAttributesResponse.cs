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

namespace TencentCloud.Ckafka.V20190819.Models
{
    using System.Collections.Generic;

    public class InstanceAttributesResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>ckafka集群实例Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>ckafka集群实例Name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>接入点 VIP 列表信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VipList")]
        public VipEntity[] VipList{ get; set; }

        /// <summary>
        /// <p>虚拟IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vip")]
        public string Vip{ get; set; }

        /// <summary>
        /// <p>虚拟端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vport")]
        public string Vport{ get; set; }

        /// <summary>
        /// <p>实例的状态。0: 创建中，1: 运行中，2: 删除中,  3: 已删除,  5: 隔离中,  7: 升级中,  -1: 创建失败</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>实例带宽，单位：Mbps</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bandwidth")]
        public long? Bandwidth{ get; set; }

        /// <summary>
        /// <p>实例的存储大小，单位：GB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskSize")]
        public long? DiskSize{ get; set; }

        /// <summary>
        /// <p>可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public long? ZoneId{ get; set; }

        /// <summary>
        /// <p>VPC 的 ID，为空表示是基础网络</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>子网 ID， 为空表示基础网络</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>实例健康状态， 1：健康，2：告警，3：异常</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Healthy")]
        public long? Healthy{ get; set; }

        /// <summary>
        /// <p>实例健康信息，当前会展示磁盘利用率，最大长度为256</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthyMessage")]
        public string HealthyMessage{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public ulong? CreateTime{ get; set; }

        /// <summary>
        /// <p>消息保存时间,单位为分钟</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MsgRetentionTime")]
        public long? MsgRetentionTime{ get; set; }

        /// <summary>
        /// <p>自动创建 Topic 配置， 若该字段为空，则表示未开启自动创建</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Config")]
        public InstanceConfigDO Config{ get; set; }

        /// <summary>
        /// <p>剩余创建分区数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemainderPartitions")]
        public long? RemainderPartitions{ get; set; }

        /// <summary>
        /// <p>剩余创建主题数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemainderTopics")]
        public long? RemainderTopics{ get; set; }

        /// <summary>
        /// <p>当前创建分区数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedPartitions")]
        public long? CreatedPartitions{ get; set; }

        /// <summary>
        /// <p>当前创建主题数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTopics")]
        public long? CreatedTopics{ get; set; }

        /// <summary>
        /// <p>标签数组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>过期时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public ulong? ExpireTime{ get; set; }

        /// <summary>
        /// <p>可用区列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneIds")]
        public long?[] ZoneIds{ get; set; }

        /// <summary>
        /// <p>ckafka集群实例版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// <p>最大分组数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxGroupNum")]
        public long? MaxGroupNum{ get; set; }

        /// <summary>
        /// <p>售卖类型,0:标准版,1:专业版</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cvm")]
        public long? Cvm{ get; set; }

        /// <summary>
        /// <p>实例类型</p><p>枚举值：</p><ul><li>profession： 专业版</li><li>premium： 高级版</li><li>serverless： serverless版</li><li>其他： 标准版（如:standards2/standard，该版本已停售）</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// <p>表示该实例支持的特性。FEATURE_SUBNET_ACL:表示acl策略支持设置子网。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Features")]
        public string[] Features{ get; set; }

        /// <summary>
        /// <p>动态消息保留策略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetentionTimeConfig")]
        public DynamicRetentionTime RetentionTimeConfig{ get; set; }

        /// <summary>
        /// <p>最大连接数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxConnection")]
        public ulong? MaxConnection{ get; set; }

        /// <summary>
        /// <p>公网带宽</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicNetwork")]
        public long? PublicNetwork{ get; set; }

        /// <summary>
        /// <p>该字段已废弃,无实际含义</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteRouteTimestamp")]
        public string DeleteRouteTimestamp{ get; set; }

        /// <summary>
        /// <p>剩余创建分区数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemainingPartitions")]
        public long? RemainingPartitions{ get; set; }

        /// <summary>
        /// <p>剩余创建主题数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemainingTopics")]
        public long? RemainingTopics{ get; set; }

        /// <summary>
        /// <p>动态硬盘扩容策略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DynamicDiskConfig")]
        public DynamicDiskConfig DynamicDiskConfig{ get; set; }

        /// <summary>
        /// <p>系统维护时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemMaintenanceTime")]
        public string SystemMaintenanceTime{ get; set; }

        /// <summary>
        /// <p>实例级别消息最大大小</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxMessageByte")]
        public ulong? MaxMessageByte{ get; set; }

        /// <summary>
        /// <p>实例计费类型  POSTPAID_BY_HOUR 按小时付费; PREPAID 包年包月</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceChargeType")]
        public string InstanceChargeType{ get; set; }

        /// <summary>
        /// <p>是否开启弹性带宽白名单<br>1:已开启弹性带宽白名单;<br>0:未开启弹性带宽白名单;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElasticBandwidthSwitch")]
        public long? ElasticBandwidthSwitch{ get; set; }

        /// <summary>
        /// <p>弹性带宽开通状态<br>1:未开启弹性带宽;<br>16: 开启弹性带宽中;<br>32:开启弹性带宽成功;<br>33:关闭弹性带宽中;<br>34:关闭弹性带宽成功;<br>64:开启弹性带宽失败;<br>65:关闭弹性带宽失败;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElasticBandwidthOpenStatus")]
        public long? ElasticBandwidthOpenStatus{ get; set; }

        /// <summary>
        /// <p>集群类型<br>CLOUD_IDC IDC集群<br>CLOUD_CVM_SHARE CVM共享集群<br>CLOUD_CVM_YUNTI 云梯CVM集群<br>CLOUD_CVM    CVM集群<br>CLOUD_CDC CDC集群<br>CLOUD_EKS_TSE EKS集群</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterType")]
        public string ClusterType{ get; set; }

        /// <summary>
        /// <p>免费分区数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FreePartitionNumber")]
        public long? FreePartitionNumber{ get; set; }

        /// <summary>
        /// <p>弹性带宽上浮值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElasticFloatBandwidth")]
        public long? ElasticFloatBandwidth{ get; set; }

        /// <summary>
        /// <p>ssl自定义证书id  仅自定义证书实例集群返回</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomCertId")]
        public string CustomCertId{ get; set; }

        /// <summary>
        /// <p>集群topic默认 unclean.leader.election.enable配置: 1 开启 0 关闭</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UncleanLeaderElectionEnable")]
        public long? UncleanLeaderElectionEnable{ get; set; }

        /// <summary>
        /// <p>实例删除保护开关: 1 开启 0 关闭</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteProtectionEnable")]
        public long? DeleteProtectionEnable{ get; set; }

        /// <summary>
        /// <p>实例级别消息保留大小</p><p>单位：bytes</p><p>默认值：-1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetentionBytes")]
        public long? RetentionBytes{ get; set; }

        /// <summary>
        /// <p>事务ID最大空闲时间，超时未提交的事务将被标记为过期</p><p>单位：ms</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransactionalIdExpirationMs")]
        public long? TransactionalIdExpirationMs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamArrayObj(map, prefix + "VipList.", this.VipList);
            this.SetParamSimple(map, prefix + "Vip", this.Vip);
            this.SetParamSimple(map, prefix + "Vport", this.Vport);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Bandwidth", this.Bandwidth);
            this.SetParamSimple(map, prefix + "DiskSize", this.DiskSize);
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "Healthy", this.Healthy);
            this.SetParamSimple(map, prefix + "HealthyMessage", this.HealthyMessage);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "MsgRetentionTime", this.MsgRetentionTime);
            this.SetParamObj(map, prefix + "Config.", this.Config);
            this.SetParamSimple(map, prefix + "RemainderPartitions", this.RemainderPartitions);
            this.SetParamSimple(map, prefix + "RemainderTopics", this.RemainderTopics);
            this.SetParamSimple(map, prefix + "CreatedPartitions", this.CreatedPartitions);
            this.SetParamSimple(map, prefix + "CreatedTopics", this.CreatedTopics);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamArraySimple(map, prefix + "ZoneIds.", this.ZoneIds);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "MaxGroupNum", this.MaxGroupNum);
            this.SetParamSimple(map, prefix + "Cvm", this.Cvm);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamArraySimple(map, prefix + "Features.", this.Features);
            this.SetParamObj(map, prefix + "RetentionTimeConfig.", this.RetentionTimeConfig);
            this.SetParamSimple(map, prefix + "MaxConnection", this.MaxConnection);
            this.SetParamSimple(map, prefix + "PublicNetwork", this.PublicNetwork);
            this.SetParamSimple(map, prefix + "DeleteRouteTimestamp", this.DeleteRouteTimestamp);
            this.SetParamSimple(map, prefix + "RemainingPartitions", this.RemainingPartitions);
            this.SetParamSimple(map, prefix + "RemainingTopics", this.RemainingTopics);
            this.SetParamObj(map, prefix + "DynamicDiskConfig.", this.DynamicDiskConfig);
            this.SetParamSimple(map, prefix + "SystemMaintenanceTime", this.SystemMaintenanceTime);
            this.SetParamSimple(map, prefix + "MaxMessageByte", this.MaxMessageByte);
            this.SetParamSimple(map, prefix + "InstanceChargeType", this.InstanceChargeType);
            this.SetParamSimple(map, prefix + "ElasticBandwidthSwitch", this.ElasticBandwidthSwitch);
            this.SetParamSimple(map, prefix + "ElasticBandwidthOpenStatus", this.ElasticBandwidthOpenStatus);
            this.SetParamSimple(map, prefix + "ClusterType", this.ClusterType);
            this.SetParamSimple(map, prefix + "FreePartitionNumber", this.FreePartitionNumber);
            this.SetParamSimple(map, prefix + "ElasticFloatBandwidth", this.ElasticFloatBandwidth);
            this.SetParamSimple(map, prefix + "CustomCertId", this.CustomCertId);
            this.SetParamSimple(map, prefix + "UncleanLeaderElectionEnable", this.UncleanLeaderElectionEnable);
            this.SetParamSimple(map, prefix + "DeleteProtectionEnable", this.DeleteProtectionEnable);
            this.SetParamSimple(map, prefix + "RetentionBytes", this.RetentionBytes);
            this.SetParamSimple(map, prefix + "TransactionalIdExpirationMs", this.TransactionalIdExpirationMs);
        }
    }
}

