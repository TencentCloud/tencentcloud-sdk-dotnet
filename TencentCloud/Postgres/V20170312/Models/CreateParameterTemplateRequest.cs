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

namespace TencentCloud.Postgres.V20170312.Models
{
    using System.Collections.Generic;

    public class CreateParameterTemplateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模板名称，长度为1～60个字符，仅支持数字,英文大小写字母、中文以及特殊字符_-./()（）[]+=：:@</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateName")]
        public string TemplateName{ get; set; }

        /// <summary>
        /// <p>数据库大版本号，例如：11，12，13。可通过<a href="https://cloud.tencent.com/document/api/409/89018">DescribeDBVersions</a>接口获取</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DBMajorVersion")]
        public string DBMajorVersion{ get; set; }

        /// <summary>
        /// <p>数据库引擎，例如：postgresql，mssql_compatible</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DBEngine")]
        public string DBEngine{ get; set; }

        /// <summary>
        /// <p>参数模板描述，长度为0～60个字符，仅支持数字,英文大小写字母、中文以及特殊字符_-./()（）[]+=：:@</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateDescription")]
        public string TemplateDescription{ get; set; }

        /// <summary>
        /// <p>复制已有模板时传入源模板 ID。与 <code>SourceInstanceId</code> 互斥，可同时传 <code>ParamList</code> 覆盖源模板中的同名参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceTemplateId")]
        public string SourceTemplateId{ get; set; }

        /// <summary>
        /// <p>从实例另存为模板时传入源实例 ID，并传入公共参数 <code>Region</code>。支持物理机本地盘实例。与 <code>SourceTemplateId</code> 互斥。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceInstanceId")]
        public string SourceInstanceId{ get; set; }

        /// <summary>
        /// <p>创建模板时指定的参数列表。复制模板或从实例另存时，列表中的参数会覆盖来源中的同名参数。每项用 Name 指定参数名，用 ExpectedValue 指定固定值。对于支持公式的参数，也可传入带花括号的公式，或传入空字符串使用平台默认公式。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamList")]
        public ParamEntry[] ParamList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateName", this.TemplateName);
            this.SetParamSimple(map, prefix + "DBMajorVersion", this.DBMajorVersion);
            this.SetParamSimple(map, prefix + "DBEngine", this.DBEngine);
            this.SetParamSimple(map, prefix + "TemplateDescription", this.TemplateDescription);
            this.SetParamSimple(map, prefix + "SourceTemplateId", this.SourceTemplateId);
            this.SetParamSimple(map, prefix + "SourceInstanceId", this.SourceInstanceId);
            this.SetParamArrayObj(map, prefix + "ParamList.", this.ParamList);
        }
    }
}

