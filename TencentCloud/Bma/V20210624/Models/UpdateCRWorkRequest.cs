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

namespace TencentCloud.Bma.V20210624.Models
{
    using System.Collections.Generic;

    public class UpdateCRWorkRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 作品ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkId")]
        public long? WorkId{ get; set; }

        /// <summary>
        /// 文件的扩展名，例如txt，docx
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentType")]
        public string ContentType{ get; set; }

        /// <summary>
        /// 内容的base64编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// 本次存证类型：0-不存证 1-存当前文件 2-存历史全量文件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertType")]
        public string CertType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkId", this.WorkId);
            this.SetParamSimple(map, prefix + "ContentType", this.ContentType);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "CertType", this.CertType);
        }
    }
}

