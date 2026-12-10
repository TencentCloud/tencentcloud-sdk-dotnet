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

namespace TencentCloud.Dts.V20211206.Models
{
    using System.Collections.Generic;

    public class DetailCheckItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 检查项的名称，如：源实例权限检查
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckItemName")]
        public string CheckItemName{ get; set; }

        /// <summary>
        /// 检查项详细内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// pass(通过)，failed(失败), warning(校验有警告，但仍通过)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckResult")]
        public string CheckResult{ get; set; }

        /// <summary>
        /// 检查项失败原因
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureReason")]
        public string FailureReason{ get; set; }

        /// <summary>
        /// 解决方案
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Solution")]
        public string Solution{ get; set; }

        /// <summary>
        /// 运行报错日志
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorLog")]
        public string[] ErrorLog{ get; set; }

        /// <summary>
        /// 详细帮助的文档链接
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HelpDoc")]
        public string[] HelpDoc{ get; set; }

        /// <summary>
        /// 跳过风险文案
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkipInfo")]
        public string SkipInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CheckItemName", this.CheckItemName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "CheckResult", this.CheckResult);
            this.SetParamSimple(map, prefix + "FailureReason", this.FailureReason);
            this.SetParamSimple(map, prefix + "Solution", this.Solution);
            this.SetParamArraySimple(map, prefix + "ErrorLog.", this.ErrorLog);
            this.SetParamArraySimple(map, prefix + "HelpDoc.", this.HelpDoc);
            this.SetParamSimple(map, prefix + "SkipInfo", this.SkipInfo);
        }
    }
}

