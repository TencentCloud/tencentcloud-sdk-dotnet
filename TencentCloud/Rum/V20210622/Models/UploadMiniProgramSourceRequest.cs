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

namespace TencentCloud.Rum.V20210622.Models
{
    using System.Collections.Generic;

    public class UploadMiniProgramSourceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>应用id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// <p>源码zip的Base64，请求包上限10240KB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileBase64")]
        public string FileBase64{ get; set; }

        /// <summary>
        /// <p>应用版本（可选）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Release")]
        public string Release{ get; set; }

        /// <summary>
        /// <p>原始文件名（可选）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "FileBase64", this.FileBase64);
            this.SetParamSimple(map, prefix + "Release", this.Release);
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
        }
    }
}

