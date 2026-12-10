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

    public class ModifyRabbitMQServerlessQueueRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例Id</p>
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
        /// <p>新修改的备注</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>MessageTTL参数单位ms,classic类型专用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MessageTTL")]
        public long? MessageTTL{ get; set; }

        /// <summary>
        /// <p>DeadLetterExchange参数。可将过期或被拒绝的消息投往指定的死信 exchange。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeadLetterExchange")]
        public string DeadLetterExchange{ get; set; }

        /// <summary>
        /// <p>DeadLetterRoutingKey参数。只能包含字母、数字、&quot;.&quot;、&quot;-&quot;，&quot;@&quot;，&quot;_&quot;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeadLetterRoutingKey")]
        public string DeadLetterRoutingKey{ get; set; }

        /// <summary>
        /// <p>投递次数</p><p>取值范围：[1, 16]</p><p>默认值：16</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeliveryLimit")]
        public ulong? DeliveryLimit{ get; set; }

        /// <summary>
        /// <p>消费超时时间</p><p>取值范围：[30, 720]</p><p>单位：分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerTimeout")]
        public ulong? ConsumerTimeout{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "VirtualHost", this.VirtualHost);
            this.SetParamSimple(map, prefix + "QueueName", this.QueueName);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "MessageTTL", this.MessageTTL);
            this.SetParamSimple(map, prefix + "DeadLetterExchange", this.DeadLetterExchange);
            this.SetParamSimple(map, prefix + "DeadLetterRoutingKey", this.DeadLetterRoutingKey);
            this.SetParamSimple(map, prefix + "DeliveryLimit", this.DeliveryLimit);
            this.SetParamSimple(map, prefix + "ConsumerTimeout", this.ConsumerTimeout);
        }
    }
}

