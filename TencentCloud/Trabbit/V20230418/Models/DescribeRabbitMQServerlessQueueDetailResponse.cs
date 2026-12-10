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

namespace TencentCloud.Trabbit.V20230418.Models
{
    using System.Collections.Generic;

    public class DescribeRabbitMQServerlessQueueDetailResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>Vhost参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirtualHost")]
        public string VirtualHost{ get; set; }

        /// <summary>
        /// <p>队列名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueueName")]
        public string QueueName{ get; set; }

        /// <summary>
        /// <p>队列类型,取值classic或quorum</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueueType")]
        public string QueueType{ get; set; }

        /// <summary>
        /// <p>在线消费者数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Consumers")]
        public long? Consumers{ get; set; }

        /// <summary>
        /// <p>持久标记</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Durable")]
        public bool? Durable{ get; set; }

        /// <summary>
        /// <p>自动清除</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoDelete")]
        public bool? AutoDelete{ get; set; }

        /// <summary>
        /// <p>备注</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>MessageTTL参数,classic类型专用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MessageTTL")]
        public long? MessageTTL{ get; set; }

        /// <summary>
        /// <p>AutoExpire参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoExpire")]
        public long? AutoExpire{ get; set; }

        /// <summary>
        /// <p>MaxLength参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxLength")]
        public long? MaxLength{ get; set; }

        /// <summary>
        /// <p>MaxLengthBytes参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxLengthBytes")]
        public long? MaxLengthBytes{ get; set; }

        /// <summary>
        /// <p>DeliveryLimit参数,quorum类型专用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeliveryLimit")]
        public long? DeliveryLimit{ get; set; }

        /// <summary>
        /// <p>OverflowBehaviour参数,取值为drop-head, reject-publish或reject-publish-dlx</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OverflowBehaviour")]
        public string OverflowBehaviour{ get; set; }

        /// <summary>
        /// <p>DeadLetterExchange参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeadLetterExchange")]
        public string DeadLetterExchange{ get; set; }

        /// <summary>
        /// <p>DeadLetterRoutingKey参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeadLetterRoutingKey")]
        public string DeadLetterRoutingKey{ get; set; }

        /// <summary>
        /// <p>SingleActiveConsumer参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SingleActiveConsumer")]
        public bool? SingleActiveConsumer{ get; set; }

        /// <summary>
        /// <p>MaximumPriority参数,classic类型专用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaximumPriority")]
        public long? MaximumPriority{ get; set; }

        /// <summary>
        /// <p>LazyMode参数,classic类型专用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LazyMode")]
        public bool? LazyMode{ get; set; }

        /// <summary>
        /// <p>MasterLocator参数,classic类型专用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterLocator")]
        public string MasterLocator{ get; set; }

        /// <summary>
        /// <p>MaxInMemoryLength参数,quorum类型专用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxInMemoryLength")]
        public long? MaxInMemoryLength{ get; set; }

        /// <summary>
        /// <p>MaxInMemoryBytes参数,quorum类型专用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxInMemoryBytes")]
        public long? MaxInMemoryBytes{ get; set; }

        /// <summary>
        /// <p>创建时间戳,单位秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public long? CreateTime{ get; set; }

        /// <summary>
        /// <p>节点</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Node")]
        public string Node{ get; set; }

        /// <summary>
        /// <p>仲裁队列死信一致性策略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeadLetterStrategy")]
        public string DeadLetterStrategy{ get; set; }

        /// <summary>
        /// <p>仲裁队列的领导者选举策略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueueLeaderLocator")]
        public string QueueLeaderLocator{ get; set; }

        /// <summary>
        /// <p>仲裁队列的初始副本组大小</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuorumInitialGroupSize")]
        public long? QuorumInitialGroupSize{ get; set; }

        /// <summary>
        /// <p>是否为独占队列</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Exclusive")]
        public bool? Exclusive{ get; set; }

        /// <summary>
        /// <p>生效的策略名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Policy")]
        public string Policy{ get; set; }

        /// <summary>
        /// <p>扩展参数 key-value</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Arguments")]
        public string Arguments{ get; set; }

        /// <summary>
        /// <p>消费超时时间</p><p>单位：分</p><p>默认值：30</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerTimeout")]
        public long? ConsumerTimeout{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "VirtualHost", this.VirtualHost);
            this.SetParamSimple(map, prefix + "QueueName", this.QueueName);
            this.SetParamSimple(map, prefix + "QueueType", this.QueueType);
            this.SetParamSimple(map, prefix + "Consumers", this.Consumers);
            this.SetParamSimple(map, prefix + "Durable", this.Durable);
            this.SetParamSimple(map, prefix + "AutoDelete", this.AutoDelete);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "MessageTTL", this.MessageTTL);
            this.SetParamSimple(map, prefix + "AutoExpire", this.AutoExpire);
            this.SetParamSimple(map, prefix + "MaxLength", this.MaxLength);
            this.SetParamSimple(map, prefix + "MaxLengthBytes", this.MaxLengthBytes);
            this.SetParamSimple(map, prefix + "DeliveryLimit", this.DeliveryLimit);
            this.SetParamSimple(map, prefix + "OverflowBehaviour", this.OverflowBehaviour);
            this.SetParamSimple(map, prefix + "DeadLetterExchange", this.DeadLetterExchange);
            this.SetParamSimple(map, prefix + "DeadLetterRoutingKey", this.DeadLetterRoutingKey);
            this.SetParamSimple(map, prefix + "SingleActiveConsumer", this.SingleActiveConsumer);
            this.SetParamSimple(map, prefix + "MaximumPriority", this.MaximumPriority);
            this.SetParamSimple(map, prefix + "LazyMode", this.LazyMode);
            this.SetParamSimple(map, prefix + "MasterLocator", this.MasterLocator);
            this.SetParamSimple(map, prefix + "MaxInMemoryLength", this.MaxInMemoryLength);
            this.SetParamSimple(map, prefix + "MaxInMemoryBytes", this.MaxInMemoryBytes);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Node", this.Node);
            this.SetParamSimple(map, prefix + "DeadLetterStrategy", this.DeadLetterStrategy);
            this.SetParamSimple(map, prefix + "QueueLeaderLocator", this.QueueLeaderLocator);
            this.SetParamSimple(map, prefix + "QuorumInitialGroupSize", this.QuorumInitialGroupSize);
            this.SetParamSimple(map, prefix + "Exclusive", this.Exclusive);
            this.SetParamSimple(map, prefix + "Policy", this.Policy);
            this.SetParamSimple(map, prefix + "Arguments", this.Arguments);
            this.SetParamSimple(map, prefix + "ConsumerTimeout", this.ConsumerTimeout);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

