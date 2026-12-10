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

namespace TencentCloud.Tsf.V20180326.Models
{
    using System.Collections.Generic;

    public class ContainerEvent : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 第一次出现的时间，以 ms 为单位的时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstTimestamp")]
        public long? FirstTimestamp{ get; set; }

        /// <summary>
        /// 最后一次出现的时间，以 ms 为单位的时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastTimestamp")]
        public long? LastTimestamp{ get; set; }

        /// <summary>
        /// 级别
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Kubernetes 资源类型，典型取值有 Deployment(部署资源)、Pod(容器组)、Service(服务资源) 等
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Kind")]
        public string Kind{ get; set; }

        /// <summary>
        /// 资源名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reason")]
        public string Reason{ get; set; }

        /// <summary>
        /// 详细描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// 出现次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Count")]
        public long? Count{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FirstTimestamp", this.FirstTimestamp);
            this.SetParamSimple(map, prefix + "LastTimestamp", this.LastTimestamp);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Kind", this.Kind);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Reason", this.Reason);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamSimple(map, prefix + "Count", this.Count);
        }
    }
}

