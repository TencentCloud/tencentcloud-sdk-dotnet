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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class DescribeFormVersionParamRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 项目Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// 模版Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CodeTemplateId")]
        public string CodeTemplateId{ get; set; }

        /// <summary>
        /// 脚本中的参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginalParams")]
        public string[] OriginalParams{ get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Page")]
        public long? Page{ get; set; }

        /// <summary>
        /// 页号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Size")]
        public long? Size{ get; set; }

        /// <summary>
        /// 来源 studio(Studio脚本)/codeTemplate(代码模版)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "CodeTemplateId", this.CodeTemplateId);
            this.SetParamArraySimple(map, prefix + "OriginalParams.", this.OriginalParams);
            this.SetParamSimple(map, prefix + "Page", this.Page);
            this.SetParamSimple(map, prefix + "Size", this.Size);
            this.SetParamSimple(map, prefix + "Source", this.Source);
        }
    }
}

