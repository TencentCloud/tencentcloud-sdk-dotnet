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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class ModelInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模型版本id, DescribeTrainingModelVersion查询模型接口时的id<br>自动学习类型的模型填写自动学习的任务id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelVersionId")]
        public string ModelVersionId{ get; set; }

        /// <summary>
        /// <p>模型id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelId")]
        public string ModelId{ get; set; }

        /// <summary>
        /// <p>模型名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// <p>模型版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelVersion")]
        public string ModelVersion{ get; set; }

        /// <summary>
        /// <p>模型来源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelSource")]
        public string ModelSource{ get; set; }

        /// <summary>
        /// <p>cos路径信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosPathInfo")]
        public CosPathInfo CosPathInfo{ get; set; }

        /// <summary>
        /// <p>GooseFSx的配置，ModelSource为GooseFSx时有效</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GooseFSx")]
        public GooseFSx GooseFSx{ get; set; }

        /// <summary>
        /// <p>模型对应的算法框架，预留</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlgorithmFramework")]
        public string AlgorithmFramework{ get; set; }

        /// <summary>
        /// <p>默认为 NORMAL, 已加速模型: ACCELERATE, 自动学习模型 AUTO_ML</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelType")]
        public string ModelType{ get; set; }

        /// <summary>
        /// <p>模型格式</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelFormat")]
        public string ModelFormat{ get; set; }

        /// <summary>
        /// <p>是否为私有化大模型</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsPrivateModel")]
        public bool? IsPrivateModel{ get; set; }

        /// <summary>
        /// <p>模型的类别 多模态MultiModal, 文本大模型 LLM</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelCategory")]
        public string ModelCategory{ get; set; }

        /// <summary>
        /// <p>数据源的配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicDataSource")]
        public PublicDataSourceFS PublicDataSource{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ModelVersionId", this.ModelVersionId);
            this.SetParamSimple(map, prefix + "ModelId", this.ModelId);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "ModelVersion", this.ModelVersion);
            this.SetParamSimple(map, prefix + "ModelSource", this.ModelSource);
            this.SetParamObj(map, prefix + "CosPathInfo.", this.CosPathInfo);
            this.SetParamObj(map, prefix + "GooseFSx.", this.GooseFSx);
            this.SetParamSimple(map, prefix + "AlgorithmFramework", this.AlgorithmFramework);
            this.SetParamSimple(map, prefix + "ModelType", this.ModelType);
            this.SetParamSimple(map, prefix + "ModelFormat", this.ModelFormat);
            this.SetParamSimple(map, prefix + "IsPrivateModel", this.IsPrivateModel);
            this.SetParamSimple(map, prefix + "ModelCategory", this.ModelCategory);
            this.SetParamObj(map, prefix + "PublicDataSource.", this.PublicDataSource);
        }
    }
}

