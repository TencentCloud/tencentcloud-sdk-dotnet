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

namespace TencentCloud.Mrs.V20200910.Models
{
    using System.Collections.Generic;

    public class ChemicalProductInfoActiveIngredient : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 文本内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public string Text{ get; set; }

        /// <summary>
        /// 活性成份的化学名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChemicalName")]
        public string ChemicalName{ get; set; }

        /// <summary>
        /// 活性成份的化学结构式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChemicalFormula")]
        public string ChemicalFormula{ get; set; }

        /// <summary>
        /// 活性成份的分子式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MolecularFormula")]
        public string MolecularFormula{ get; set; }

        /// <summary>
        /// 活性成份的分子量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MolecularWeight")]
        public string MolecularWeight{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Text", this.Text);
            this.SetParamSimple(map, prefix + "ChemicalName", this.ChemicalName);
            this.SetParamSimple(map, prefix + "ChemicalFormula", this.ChemicalFormula);
            this.SetParamSimple(map, prefix + "MolecularFormula", this.MolecularFormula);
            this.SetParamSimple(map, prefix + "MolecularWeight", this.MolecularWeight);
        }
    }
}

