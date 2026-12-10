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

namespace TencentCloud.Tdid.V20210519.Models
{
    using System.Collections.Generic;

    public class SetTDidAttributeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// DID标识符
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Did")]
        public string Did{ get; set; }

        /// <summary>
        /// 属性名值对数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Attributes")]
        public DidAttribute[] Attributes{ get; set; }

        /// <summary>
        /// DID应用Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DAPId")]
        public ulong? DAPId{ get; set; }

        /// <summary>
        /// 操作鉴权凭证
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperateCredential")]
        public string OperateCredential{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Did", this.Did);
            this.SetParamArrayObj(map, prefix + "Attributes.", this.Attributes);
            this.SetParamSimple(map, prefix + "DAPId", this.DAPId);
            this.SetParamSimple(map, prefix + "OperateCredential", this.OperateCredential);
        }
    }
}

