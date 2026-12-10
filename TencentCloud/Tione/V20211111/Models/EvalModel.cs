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

    public class EvalModel : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模型通过CFS路径指定</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelCFSConfig")]
        public SimpleCFSConfig ModelCFSConfig{ get; set; }

        /// <summary>
        /// <p>内置大模型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicAlgo")]
        public PublicAlgo PublicAlgo{ get; set; }

        /// <summary>
        /// <p>推理超参</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InferParam")]
        public string InferParam{ get; set; }

        /// <summary>
        /// <p>推理服务启动参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceCommand")]
        public string ModelServiceCommand{ get; set; }

        /// <summary>
        /// <p>推理服务环境变量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceEnvs")]
        public EvaluationModelServiceEnv[] ModelServiceEnvs{ get; set; }

        /// <summary>
        /// <p>评测脚本环境变量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationFrameworkEnvs")]
        public EvaluationFrameworkEnv[] EvaluationFrameworkEnvs{ get; set; }

        /// <summary>
        /// <p>评测 system prompt</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemPrompt")]
        public string SystemPrompt{ get; set; }

        /// <summary>
        /// <p>模型名称（如果有）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>模型服务调用信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceAPIInfo")]
        public ModelServiceAPIInfo ModelServiceAPIInfo{ get; set; }

        /// <summary>
        /// <p>第三方API调用信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThirdPartyAPIInfo")]
        public ThirdPartyAPIInfo ThirdPartyAPIInfo{ get; set; }

        /// <summary>
        /// <p>数据源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicDataSource")]
        public PublicDataSourceFS PublicDataSource{ get; set; }

        /// <summary>
        /// <p>GooseFSx文件系统配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GooseFSx")]
        public GooseFSx GooseFSx{ get; set; }

        /// <summary>
        /// <p>COS物料</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosPathInfo")]
        public CosPathInfo CosPathInfo{ get; set; }

        /// <summary>
        /// <p>评测集中推理结果作为模型的输出</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InferredResultsAsModel")]
        public InferredResultsAsModel InferredResultsAsModel{ get; set; }

        /// <summary>
        /// <p>指标复用的配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricsReuseSpecs")]
        public MetricsReuseSpec[] MetricsReuseSpecs{ get; set; }

        /// <summary>
        /// <p>推理服务的镜像</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceImageInfo")]
        public ImageInfo ModelServiceImageInfo{ get; set; }

        /// <summary>
        /// <p>GooseFS配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GooseFSSource")]
        public GooseFS GooseFSSource{ get; set; }

        /// <summary>
        /// 本模型在本次评测中关联的基线标准 ID；填写时校验基线是否存在
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BaselineIdList")]
        public string[] BaselineIdList{ get; set; }

        /// <summary>
        /// 供应商名称；MANAGED 模式可不传，由后端从配置覆盖
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupplierName")]
        public string SupplierName{ get; set; }

        /// <summary>
        /// GooseFSx 客户端集群 ID；PublicDataSource 底层为 GooseFSx 时填写，与训练保持一致
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GooseFSxClientClusterId")]
        public string GooseFSxClientClusterId{ get; set; }

        /// <summary>
        /// 模型版本；历史数据和非页面调用允许为空
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// 模型卡型；历史数据和非页面调用允许为空
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GPUType")]
        public string GPUType{ get; set; }

        /// <summary>
        /// 模型信息来源；空字符串兼容历史调用；MANAGED 仅支持效果评测和性能评测
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelSource")]
        public string ModelSource{ get; set; }

        /// <summary>
        /// 配置管理中的模型 ID；MANAGED 时与 SupplierId 同时必填
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationModelInfoId")]
        public string EvaluationModelInfoId{ get; set; }

        /// <summary>
        /// 配置管理中的供应商 ID；MANAGED 时与 EvaluationModelInfoId 同时必填 MANAGED 模式下，后端使用配置覆盖 Name、Version、GPUType、SupplierName 和 ThirdPartyAPIInfo
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupplierId")]
        public string SupplierId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "ModelCFSConfig.", this.ModelCFSConfig);
            this.SetParamObj(map, prefix + "PublicAlgo.", this.PublicAlgo);
            this.SetParamSimple(map, prefix + "InferParam", this.InferParam);
            this.SetParamSimple(map, prefix + "ModelServiceCommand", this.ModelServiceCommand);
            this.SetParamArrayObj(map, prefix + "ModelServiceEnvs.", this.ModelServiceEnvs);
            this.SetParamArrayObj(map, prefix + "EvaluationFrameworkEnvs.", this.EvaluationFrameworkEnvs);
            this.SetParamSimple(map, prefix + "SystemPrompt", this.SystemPrompt);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamObj(map, prefix + "ModelServiceAPIInfo.", this.ModelServiceAPIInfo);
            this.SetParamObj(map, prefix + "ThirdPartyAPIInfo.", this.ThirdPartyAPIInfo);
            this.SetParamObj(map, prefix + "PublicDataSource.", this.PublicDataSource);
            this.SetParamObj(map, prefix + "GooseFSx.", this.GooseFSx);
            this.SetParamObj(map, prefix + "CosPathInfo.", this.CosPathInfo);
            this.SetParamObj(map, prefix + "InferredResultsAsModel.", this.InferredResultsAsModel);
            this.SetParamArrayObj(map, prefix + "MetricsReuseSpecs.", this.MetricsReuseSpecs);
            this.SetParamObj(map, prefix + "ModelServiceImageInfo.", this.ModelServiceImageInfo);
            this.SetParamObj(map, prefix + "GooseFSSource.", this.GooseFSSource);
            this.SetParamArraySimple(map, prefix + "BaselineIdList.", this.BaselineIdList);
            this.SetParamSimple(map, prefix + "SupplierName", this.SupplierName);
            this.SetParamSimple(map, prefix + "GooseFSxClientClusterId", this.GooseFSxClientClusterId);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "GPUType", this.GPUType);
            this.SetParamSimple(map, prefix + "ModelSource", this.ModelSource);
            this.SetParamSimple(map, prefix + "EvaluationModelInfoId", this.EvaluationModelInfoId);
            this.SetParamSimple(map, prefix + "SupplierId", this.SupplierId);
        }
    }
}

