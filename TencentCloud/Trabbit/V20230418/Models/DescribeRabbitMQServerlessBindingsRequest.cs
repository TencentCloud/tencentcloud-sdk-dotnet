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

    public class DescribeRabbitMQServerlessBindingsRequest : TencentCloud.Common.AbstractModel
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
        /// <p>分页offset</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// <p>分页limit</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>搜索关键词，根据源exchange名称/目标资源名称进行模糊搜索</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchWord")]
        public string SearchWord{ get; set; }

        /// <summary>
        /// <p>根据源Exchange精准搜索过滤</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceExchange")]
        public string SourceExchange{ get; set; }

        /// <summary>
        /// <p>根据目标QueueName精准搜索过滤，和DestinationExchange过滤不可同时设置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueueName")]
        public string QueueName{ get; set; }

        /// <summary>
        /// <p>根据目标Exchange精准搜索过滤，和QueueName过滤不可同时设置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestinationExchange")]
        public string DestinationExchange{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "VirtualHost", this.VirtualHost);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "SearchWord", this.SearchWord);
            this.SetParamSimple(map, prefix + "SourceExchange", this.SourceExchange);
            this.SetParamSimple(map, prefix + "QueueName", this.QueueName);
            this.SetParamSimple(map, prefix + "DestinationExchange", this.DestinationExchange);
        }
    }
}

