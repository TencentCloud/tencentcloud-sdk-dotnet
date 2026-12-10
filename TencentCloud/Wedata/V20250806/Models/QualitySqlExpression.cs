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

namespace TencentCloud.Wedata.V20250806.Models
{
    using System.Collections.Generic;

    public class QualitySqlExpression : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// sql表达式表名
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableExpressions")]
        public QualitySqlExpressionTable[] TableExpressions{ get; set; }

        /// <summary>
        /// sql表达式字段名
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamExpressions")]
        public string[] ParamExpressions{ get; set; }

        /// <summary>
        /// 新增模型检测类系统模板sql中占位符集合
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemTemplateExpressions")]
        public string[] SystemTemplateExpressions{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "TableExpressions.", this.TableExpressions);
            this.SetParamArraySimple(map, prefix + "ParamExpressions.", this.ParamExpressions);
            this.SetParamArraySimple(map, prefix + "SystemTemplateExpressions.", this.SystemTemplateExpressions);
        }
    }
}

