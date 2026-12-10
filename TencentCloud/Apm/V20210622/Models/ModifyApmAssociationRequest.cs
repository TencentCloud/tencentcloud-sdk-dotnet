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

namespace TencentCloud.Apm.V20210622.Models
{
    using System.Collections.Generic;

    public class ModifyApmAssociationRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>关联的产品名，当前只支持Prometheus、CKafka</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductName")]
        public string ProductName{ get; set; }

        /// <summary>
        /// <p>关联关系的状态：// 关联关系状态：1（启用）、2（不启用）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// <p>业务系统ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>关联的产品实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeerId")]
        public string PeerId{ get; set; }

        /// <summary>
        /// <p>关联产品所在地域，如 TDEM 业务系统所在地域（例如 ap-shanghai）。该值写入关联记录，并决定 APM 回查该关联产品时请求的地域；为空时取公共参数 Region。ProductName 为 TDEM 时必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeerRegion")]
        public string PeerRegion{ get; set; }

        /// <summary>
        /// <p>CKafka消息主题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Topic")]
        public string Topic{ get; set; }

        /// <summary>
        /// <p>Ckafka消息主题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricTopic")]
        public string MetricTopic{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProductName", this.ProductName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "PeerId", this.PeerId);
            this.SetParamSimple(map, prefix + "PeerRegion", this.PeerRegion);
            this.SetParamSimple(map, prefix + "Topic", this.Topic);
            this.SetParamSimple(map, prefix + "MetricTopic", this.MetricTopic);
        }
    }
}

