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

namespace TencentCloud.Es.V20250101.Models
{
    using System.Collections.Generic;

    public class DocumentParseConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 0:图片以链接形式返回
        /// 1:返回图片中提取的文本内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageResponseType")]
        public ulong? ImageResponseType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageResponseType", this.ImageResponseType);
        }
    }
}

