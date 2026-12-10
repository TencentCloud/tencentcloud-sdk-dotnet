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

namespace TencentCloud.Asr.V20190614.Models
{
    using System.Collections.Generic;

    public class ModifyCustomizationRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 要修改的模型ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelId")]
        public string ModelId{ get; set; }

        /// <summary>
        /// 要修改的模型名称，长度需在1-20个字符之间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// 要修改的模型类型，为8k或者16k
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelType")]
        public string ModelType{ get; set; }

        /// <summary>
        /// 要修改的模型语料的下载地址，目前仅支持腾讯云cos
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TextUrl")]
        public string TextUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ModelId", this.ModelId);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "ModelType", this.ModelType);
            this.SetParamSimple(map, prefix + "TextUrl", this.TextUrl);
        }
    }
}

