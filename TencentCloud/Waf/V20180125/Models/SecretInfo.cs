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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class SecretInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 密钥上传方式，可选值：manual、upload
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretSource")]
        public string SecretSource{ get; set; }

        /// <summary>
        /// 密钥内容（用户手动输入/前端从密钥文件提取出的密钥内容）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretKey")]
        public string SecretKey{ get; set; }

        /// <summary>
        /// 上传的密钥文件文件名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SecretSource", this.SecretSource);
            this.SetParamSimple(map, prefix + "SecretKey", this.SecretKey);
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
        }
    }
}

