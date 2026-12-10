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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class CorpShareConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>企业共享开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>共享范围类型，1：企业全员，2：指定账户，3：指定空间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareScope")]
        public long? ShareScope{ get; set; }

        /// <summary>
        /// <p>企业共享应用标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagIdList")]
        public string[] TagIdList{ get; set; }

        /// <summary>
        /// <p>共享范围信息(用户时StrId为uin,Name为用户名称;空间时StrId为空间ID,Name为空间名称)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareScopeList")]
        public Identity[] ShareScopeList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "ShareScope", this.ShareScope);
            this.SetParamArraySimple(map, prefix + "TagIdList.", this.TagIdList);
            this.SetParamArrayObj(map, prefix + "ShareScopeList.", this.ShareScopeList);
        }
    }
}

