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

namespace TencentCloud.Hai.V20230812.Models
{
    using System.Collections.Generic;

    public class ImageInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>tcr仓库地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageRegistryUrl")]
        public string ImageRegistryUrl{ get; set; }

        /// <summary>
        /// <p>仓库用户名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageRegistryUsername")]
        public string ImageRegistryUsername{ get; set; }

        /// <summary>
        /// <p>仓库密码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageRegistryPassword")]
        public string ImageRegistryPassword{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageRegistryUrl", this.ImageRegistryUrl);
            this.SetParamSimple(map, prefix + "ImageRegistryUsername", this.ImageRegistryUsername);
            this.SetParamSimple(map, prefix + "ImageRegistryPassword", this.ImageRegistryPassword);
        }
    }
}

