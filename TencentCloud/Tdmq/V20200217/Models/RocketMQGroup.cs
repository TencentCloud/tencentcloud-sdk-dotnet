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

namespace TencentCloud.Tdmq.V20200217.Models
{
    using System.Collections.Generic;

    public class RocketMQGroup : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 消费组名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 在线消费者数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerNum")]
        public ulong? ConsumerNum{ get; set; }

        /// <summary>
        /// 消费TPS
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TPS")]
        [System.Obsolete]
        public ulong? TPS{ get; set; }

        /// <summary>
        /// 总堆积数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalAccumulative")]
        [System.Obsolete]
        public long? TotalAccumulative{ get; set; }

        /// <summary>
        /// 0表示集群消费模式，1表示广播消费模式，-1表示未知
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumptionMode")]
        public long? ConsumptionMode{ get; set; }

        /// <summary>
        /// 是否允许消费
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadEnabled")]
        public bool? ReadEnabled{ get; set; }

        /// <summary>
        /// 重试队列分区数
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetryPartitionNum")]
        public ulong? RetryPartitionNum{ get; set; }

        /// <summary>
        /// 创建时间，以毫秒为单位
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public ulong? CreateTime{ get; set; }

        /// <summary>
        /// 修改时间，以毫秒为单位
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public ulong? UpdateTime{ get; set; }

        /// <summary>
        /// 客户端协议
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientProtocol")]
        public string ClientProtocol{ get; set; }

        /// <summary>
        /// 说明信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// 消费者类型，枚举值ACTIVELY, PASSIVELY
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerType")]
        public string ConsumerType{ get; set; }

        /// <summary>
        /// 是否开启广播消费
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BroadcastEnabled")]
        public bool? BroadcastEnabled{ get; set; }

        /// <summary>
        /// Group类型
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupType")]
        public string GroupType{ get; set; }

        /// <summary>
        /// 重试次数
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetryMaxTimes")]
        public ulong? RetryMaxTimes{ get; set; }

        /// <summary>
        /// 实例ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 命名空间
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// 订阅的主题个数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubscribeTopicNum")]
        public long? SubscribeTopicNum{ get; set; }

        /// <summary>
        /// 绑定的标签列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagList")]
        public Tag[] TagList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ConsumerNum", this.ConsumerNum);
            this.SetParamSimple(map, prefix + "TPS", this.TPS);
            this.SetParamSimple(map, prefix + "TotalAccumulative", this.TotalAccumulative);
            this.SetParamSimple(map, prefix + "ConsumptionMode", this.ConsumptionMode);
            this.SetParamSimple(map, prefix + "ReadEnabled", this.ReadEnabled);
            this.SetParamSimple(map, prefix + "RetryPartitionNum", this.RetryPartitionNum);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "ClientProtocol", this.ClientProtocol);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "ConsumerType", this.ConsumerType);
            this.SetParamSimple(map, prefix + "BroadcastEnabled", this.BroadcastEnabled);
            this.SetParamSimple(map, prefix + "GroupType", this.GroupType);
            this.SetParamSimple(map, prefix + "RetryMaxTimes", this.RetryMaxTimes);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "SubscribeTopicNum", this.SubscribeTopicNum);
            this.SetParamArrayObj(map, prefix + "TagList.", this.TagList);
        }
    }
}

