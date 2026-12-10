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

    public class CreateRabbitMQVirtualHostRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例 ID，形如amqp-xxxxxxxx。有效的 InstanceId 可通过登录 <a href="https://console.cloud.tencent.com/trabbitmq/cluster?rid=1">TDMQ RabbitMQ 控制台</a>查询。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>vhost名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirtualHost")]
        public string VirtualHost{ get; set; }

        /// <summary>
        /// <p>描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>消息轨迹开关,true打开,false关闭,默认关闭</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TraceFlag")]
        public bool? TraceFlag{ get; set; }

        /// <summary>
        /// <p>是否创建镜像队列策略，默认值 true。该参数对4.x集群不生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MirrorQueuePolicyFlag")]
        public bool? MirrorQueuePolicyFlag{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "VirtualHost", this.VirtualHost);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "TraceFlag", this.TraceFlag);
            this.SetParamSimple(map, prefix + "MirrorQueuePolicyFlag", this.MirrorQueuePolicyFlag);
        }
    }
}

