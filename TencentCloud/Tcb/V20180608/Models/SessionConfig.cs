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

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class SessionConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>session 来源，三选一：&#39;HEADER&#39;, &#39;COOKIE&#39;, &#39;QUERY_STRING&#39;</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionSource")]
        public string SessionSource{ get; set; }

        /// <summary>
        /// <p>session 名称，以字母开头，非首字母可包含数字、字母、下划线、中划线，长度5-40个字符</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionName")]
        public string SessionName{ get; set; }

        /// <summary>
        /// <p>最大并发会话数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaximumConcurrencySessionPerInstance")]
        public long? MaximumConcurrencySessionPerInstance{ get; set; }

        /// <summary>
        /// <p>生命周期</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaximumTTLInSeconds")]
        public long? MaximumTTLInSeconds{ get; set; }

        /// <summary>
        /// <p>空闲时长</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaximumIdleTimeInSeconds")]
        public long? MaximumIdleTimeInSeconds{ get; set; }

        /// <summary>
        /// <p>session 对应的路径信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionPath")]
        public string SessionPath{ get; set; }

        /// <summary>
        /// <p>自动销毁 FATAL、自动暂停PAUSE， 只有启动安全隔离的时候才会有</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdleTimeoutStrategy")]
        public string IdleTimeoutStrategy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SessionSource", this.SessionSource);
            this.SetParamSimple(map, prefix + "SessionName", this.SessionName);
            this.SetParamSimple(map, prefix + "MaximumConcurrencySessionPerInstance", this.MaximumConcurrencySessionPerInstance);
            this.SetParamSimple(map, prefix + "MaximumTTLInSeconds", this.MaximumTTLInSeconds);
            this.SetParamSimple(map, prefix + "MaximumIdleTimeInSeconds", this.MaximumIdleTimeInSeconds);
            this.SetParamSimple(map, prefix + "SessionPath", this.SessionPath);
            this.SetParamSimple(map, prefix + "IdleTimeoutStrategy", this.IdleTimeoutStrategy);
        }
    }
}

