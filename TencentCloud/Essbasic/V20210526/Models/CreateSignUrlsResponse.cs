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

namespace TencentCloud.Essbasic.V20210526.Models
{
    using System.Collections.Generic;

    public class CreateSignUrlsResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>生成的签署参与者的签署链接信息数组。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignUrlInfos")]
        public SignUrlInfo[] SignUrlInfos{ get; set; }

        /// <summary>
        /// <p>生成失败时的错误信息，成功返回”“，顺序和出参SignUrlInfos保持一致</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorMessages")]
        public string[] ErrorMessages{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "SignUrlInfos.", this.SignUrlInfos);
            this.SetParamArraySimple(map, prefix + "ErrorMessages.", this.ErrorMessages);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

