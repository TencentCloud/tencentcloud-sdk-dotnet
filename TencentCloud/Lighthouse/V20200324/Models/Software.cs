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

namespace TencentCloud.Lighthouse.V20200324.Models
{
    using System.Collections.Generic;

    public class Software : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 软件名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 软件版本。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// 软件图片 URL。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageUrl")]
        public string ImageUrl{ get; set; }

        /// <summary>
        /// 软件安装目录。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstallDir")]
        public string InstallDir{ get; set; }

        /// <summary>
        /// 软件详情列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetailSet")]
        public SoftwareDetail[] DetailSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "ImageUrl", this.ImageUrl);
            this.SetParamSimple(map, prefix + "InstallDir", this.InstallDir);
            this.SetParamArrayObj(map, prefix + "DetailSet.", this.DetailSet);
        }
    }
}

