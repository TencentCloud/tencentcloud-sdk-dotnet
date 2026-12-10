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

namespace TencentCloud.Ess.V20201111.Models
{
    using System.Collections.Generic;

    public class ExtendScene : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 印章来源类型
        /// 印章来源类型包括下面几种：
        /// <ul>
        /// <li>CREATE-客户上传图片创建</li>
        /// <li>GENERATE-系统模板印章生成</li>
        /// <li>SIST_SEAL-深圳电子印章</li>
        /// </ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GenerateType")]
        public string GenerateType{ get; set; }

        /// <summary>
        /// 印章来源类型描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GenerateTypeDesc")]
        public string GenerateTypeDesc{ get; set; }

        /// <summary>
        /// 印章来源logo
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GenerateTypeLogo")]
        public string GenerateTypeLogo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GenerateType", this.GenerateType);
            this.SetParamSimple(map, prefix + "GenerateTypeDesc", this.GenerateTypeDesc);
            this.SetParamSimple(map, prefix + "GenerateTypeLogo", this.GenerateTypeLogo);
        }
    }
}

