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

namespace TencentCloud.Tokenhub.V20260322.Models
{
    using System.Collections.Generic;

    public class UsageDetailItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>主账号 UIN。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// <p>模型名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// <p>APIKey ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiKeyId")]
        public string ApiKeyId{ get; set; }

        /// <summary>
        /// <p>APIKey 名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiKeyName")]
        public string ApiKeyName{ get; set; }

        /// <summary>
        /// <p>请求 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }

        /// <summary>
        /// <p>请求时间（RFC3339 格式）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestTime")]
        public string RequestTime{ get; set; }

        /// <summary>
        /// <p>输入 token 数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputToken")]
        public long? InputToken{ get; set; }

        /// <summary>
        /// <p>缓存 token 数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheToken")]
        public long? CacheToken{ get; set; }

        /// <summary>
        /// <p>输出 token 数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputToken")]
        public long? OutputToken{ get; set; }

        /// <summary>
        /// <p>总 token 数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalToken")]
        public long? TotalToken{ get; set; }

        /// <summary>
        /// <p>未命中缓存输入消耗额度。单位说明如下：</p><ul><li>套餐类型为专业套餐（enterprise），单位取值为积分；</li><li>套餐类型轻享套餐（enterprise-auto），单位取值为 token。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputQuota")]
        public string InputQuota{ get; set; }

        /// <summary>
        /// <p>缓存消耗额度。单位说明如下：</p><ul><li>套餐类型为专业套餐（enterprise），单位取值为积分；</li><li>套餐类型轻享套餐（enterprise-auto），单位取值为 token。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheQuota")]
        public string CacheQuota{ get; set; }

        /// <summary>
        /// <p>输出消耗额度。单位说明如下：</p><ul><li>套餐类型为专业套餐（enterprise），单位取值为积分；</li><li>套餐类型轻享套餐（enterprise-auto），单位取值为 token。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputQuota")]
        public string OutputQuota{ get; set; }

        /// <summary>
        /// <p>总消耗额度。单位说明如下：</p><ul><li>套餐类型为专业套餐（enterprise），单位取值为积分；</li><li>套餐类型轻享套餐（enterprise-auto），单位取值为 token。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalQuota")]
        public string TotalQuota{ get; set; }

        /// <summary>
        /// <p>协议类型，如 /plan/v3/chat/completions</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// <p>客户端会话标识（X-Session-ID 原值，≤256 字节）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public string SessionId{ get; set; }

        /// <summary>
        /// <p>写缓存（5 分钟 TTL）积分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheWrite5mQuota")]
        public string CacheWrite5mQuota{ get; set; }

        /// <summary>
        /// <p>写缓存（1 小时 TTL）积分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheWrite1hQuota")]
        public string CacheWrite1hQuota{ get; set; }

        /// <summary>
        /// <p>写缓存（5 分钟 TTL）token 数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheWrite5mToken")]
        public long? CacheWrite5mToken{ get; set; }

        /// <summary>
        /// <p>写缓存（1 小时 TTL）token 数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheWrite1hToken")]
        public long? CacheWrite1hToken{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "ApiKeyId", this.ApiKeyId);
            this.SetParamSimple(map, prefix + "ApiKeyName", this.ApiKeyName);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
            this.SetParamSimple(map, prefix + "RequestTime", this.RequestTime);
            this.SetParamSimple(map, prefix + "InputToken", this.InputToken);
            this.SetParamSimple(map, prefix + "CacheToken", this.CacheToken);
            this.SetParamSimple(map, prefix + "OutputToken", this.OutputToken);
            this.SetParamSimple(map, prefix + "TotalToken", this.TotalToken);
            this.SetParamSimple(map, prefix + "InputQuota", this.InputQuota);
            this.SetParamSimple(map, prefix + "CacheQuota", this.CacheQuota);
            this.SetParamSimple(map, prefix + "OutputQuota", this.OutputQuota);
            this.SetParamSimple(map, prefix + "TotalQuota", this.TotalQuota);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamSimple(map, prefix + "CacheWrite5mQuota", this.CacheWrite5mQuota);
            this.SetParamSimple(map, prefix + "CacheWrite1hQuota", this.CacheWrite1hQuota);
            this.SetParamSimple(map, prefix + "CacheWrite5mToken", this.CacheWrite5mToken);
            this.SetParamSimple(map, prefix + "CacheWrite1hToken", this.CacheWrite1hToken);
        }
    }
}

