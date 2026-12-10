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

namespace TencentCloud.Captcha.V20190722.Models
{
    using System.Collections.Generic;

    public class RequestTrendObj : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 时间参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ftime")]
        public string Ftime{ get; set; }

        /// <summary>
        /// 请求量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestAction")]
        public long? RequestAction{ get; set; }

        /// <summary>
        /// 验证量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestVerify")]
        public long? RequestVerify{ get; set; }

        /// <summary>
        /// 通过量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestThroughput")]
        public long? RequestThroughput{ get; set; }

        /// <summary>
        /// 拦截量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestIntercept")]
        public ulong? RequestIntercept{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Ftime", this.Ftime);
            this.SetParamSimple(map, prefix + "RequestAction", this.RequestAction);
            this.SetParamSimple(map, prefix + "RequestVerify", this.RequestVerify);
            this.SetParamSimple(map, prefix + "RequestThroughput", this.RequestThroughput);
            this.SetParamSimple(map, prefix + "RequestIntercept", this.RequestIntercept);
        }
    }
}

