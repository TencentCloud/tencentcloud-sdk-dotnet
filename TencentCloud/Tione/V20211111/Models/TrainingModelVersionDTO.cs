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

    public class TrainingModelVersionDTO : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 模型id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingModelId")]
        public string TrainingModelId{ get; set; }

        /// <summary>
        /// 模型版本id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingModelVersionId")]
        public string TrainingModelVersionId{ get; set; }

        /// <summary>
        /// 模型版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingModelVersion")]
        public string TrainingModelVersion{ get; set; }

        /// <summary>
        /// 模型来源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingModelSource")]
        public string TrainingModelSource{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingModelCreateTime")]
        public string TrainingModelCreateTime{ get; set; }

        /// <summary>
        /// 创建人uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingModelCreator")]
        public string TrainingModelCreator{ get; set; }

        /// <summary>
        /// 算法框架
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlgorithmFramework")]
        public string AlgorithmFramework{ get; set; }

        /// <summary>
        /// 推理环境
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReasoningEnvironment")]
        public string ReasoningEnvironment{ get; set; }

        /// <summary>
        /// 推理环境来源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReasoningEnvironmentSource")]
        public string ReasoningEnvironmentSource{ get; set; }

        /// <summary>
        /// 模型指标
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingModelIndex")]
        public string TrainingModelIndex{ get; set; }

        /// <summary>
        /// 训练任务名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingJobName")]
        public string TrainingJobName{ get; set; }

        /// <summary>
        /// 模型cos路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingModelCosPath")]
        public CosPathInfo TrainingModelCosPath{ get; set; }

        /// <summary>
        /// 模型名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingModelName")]
        public string TrainingModelName{ get; set; }

        /// <summary>
        /// 训练任务id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingJobId")]
        public string TrainingJobId{ get; set; }

        /// <summary>
        /// 自定义推理环境
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReasoningImageInfo")]
        public ImageInfo ReasoningImageInfo{ get; set; }

        /// <summary>
        /// 模型版本创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 模型处理状态
        /// STATUS_SUCCESS：导入成功，STATUS_FAILED：导入失败 ，STATUS_RUNNING：导入中
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingModelStatus")]
        public string TrainingModelStatus{ get; set; }

        /// <summary>
        /// 模型处理进度
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingModelProgress")]
        public ulong? TrainingModelProgress{ get; set; }

        /// <summary>
        /// 模型错误信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingModelErrorMsg")]
        public string TrainingModelErrorMsg{ get; set; }

        /// <summary>
        /// 模型格式
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingModelFormat")]
        public string TrainingModelFormat{ get; set; }

        /// <summary>
        /// 模型版本类型
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionType")]
        public string VersionType{ get; set; }

        /// <summary>
        /// GPU类型
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GPUType")]
        public string GPUType{ get; set; }

        /// <summary>
        /// 模型自动清理开关
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoClean")]
        public string AutoClean{ get; set; }

        /// <summary>
        /// 模型清理周期
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelCleanPeriod")]
        public ulong? ModelCleanPeriod{ get; set; }

        /// <summary>
        /// 模型数量保留上限
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxReservedModels")]
        public ulong? MaxReservedModels{ get; set; }

        /// <summary>
        /// 模型热更新目录
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelHotUpdatePath")]
        public CosPathInfo ModelHotUpdatePath{ get; set; }

        /// <summary>
        /// 推理环境id
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReasoningEnvironmentId")]
        public string ReasoningEnvironmentId{ get; set; }

        /// <summary>
        /// 训练任务版本
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingJobVersion")]
        public string TrainingJobVersion{ get; set; }

        /// <summary>
        /// 训练偏好
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingPreference")]
        public string TrainingPreference{ get; set; }

        /// <summary>
        /// 自动学习任务id
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoMLTaskId")]
        public string AutoMLTaskId{ get; set; }

        /// <summary>
        /// 是否QAT模型
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsQAT")]
        public bool? IsQAT{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TrainingModelId", this.TrainingModelId);
            this.SetParamSimple(map, prefix + "TrainingModelVersionId", this.TrainingModelVersionId);
            this.SetParamSimple(map, prefix + "TrainingModelVersion", this.TrainingModelVersion);
            this.SetParamSimple(map, prefix + "TrainingModelSource", this.TrainingModelSource);
            this.SetParamSimple(map, prefix + "TrainingModelCreateTime", this.TrainingModelCreateTime);
            this.SetParamSimple(map, prefix + "TrainingModelCreator", this.TrainingModelCreator);
            this.SetParamSimple(map, prefix + "AlgorithmFramework", this.AlgorithmFramework);
            this.SetParamSimple(map, prefix + "ReasoningEnvironment", this.ReasoningEnvironment);
            this.SetParamSimple(map, prefix + "ReasoningEnvironmentSource", this.ReasoningEnvironmentSource);
            this.SetParamSimple(map, prefix + "TrainingModelIndex", this.TrainingModelIndex);
            this.SetParamSimple(map, prefix + "TrainingJobName", this.TrainingJobName);
            this.SetParamObj(map, prefix + "TrainingModelCosPath.", this.TrainingModelCosPath);
            this.SetParamSimple(map, prefix + "TrainingModelName", this.TrainingModelName);
            this.SetParamSimple(map, prefix + "TrainingJobId", this.TrainingJobId);
            this.SetParamObj(map, prefix + "ReasoningImageInfo.", this.ReasoningImageInfo);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "TrainingModelStatus", this.TrainingModelStatus);
            this.SetParamSimple(map, prefix + "TrainingModelProgress", this.TrainingModelProgress);
            this.SetParamSimple(map, prefix + "TrainingModelErrorMsg", this.TrainingModelErrorMsg);
            this.SetParamSimple(map, prefix + "TrainingModelFormat", this.TrainingModelFormat);
            this.SetParamSimple(map, prefix + "VersionType", this.VersionType);
            this.SetParamSimple(map, prefix + "GPUType", this.GPUType);
            this.SetParamSimple(map, prefix + "AutoClean", this.AutoClean);
            this.SetParamSimple(map, prefix + "ModelCleanPeriod", this.ModelCleanPeriod);
            this.SetParamSimple(map, prefix + "MaxReservedModels", this.MaxReservedModels);
            this.SetParamObj(map, prefix + "ModelHotUpdatePath.", this.ModelHotUpdatePath);
            this.SetParamSimple(map, prefix + "ReasoningEnvironmentId", this.ReasoningEnvironmentId);
            this.SetParamSimple(map, prefix + "TrainingJobVersion", this.TrainingJobVersion);
            this.SetParamSimple(map, prefix + "TrainingPreference", this.TrainingPreference);
            this.SetParamSimple(map, prefix + "AutoMLTaskId", this.AutoMLTaskId);
            this.SetParamSimple(map, prefix + "IsQAT", this.IsQAT);
        }
    }
}

