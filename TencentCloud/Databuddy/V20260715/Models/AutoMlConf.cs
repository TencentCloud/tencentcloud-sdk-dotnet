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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class AutoMlConf : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 评估指标（必填）。取值范围随实验类型不同：CLASSIFICATION：auto/f1/log_loss/precision/accuracy/roc_auc/rmse/mae（默认 auto，等价 log_loss）；REGRESSION：auto/deviance/rmse/mae/r2/mse（默认 auto，等价 deviance）；FORECASTING：smape/mse/rmse/mae/mdape（默认 smape）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationMetric")]
        public string EvaluationMetric{ get; set; }

        /// <summary>
        /// 搜索空间算法框架列表（必填）。取值范围随实验类型不同：CLASSIFICATION、REGRESSION：sklearn/xgboost/lightgbm；FORECASTING：Prophet/ARIMA/Deep-AR。未传或为空时默认使用该实验类型支持的全部算法
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchSpace")]
        public string[] SearchSpace{ get; set; }

        /// <summary>
        /// 最大运行时间（分钟），默认60
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxRuntimeMinutes")]
        public long? MaxRuntimeMinutes{ get; set; }

        /// <summary>
        /// 最大运行次数，默认100
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxRunCount")]
        public long? MaxRunCount{ get; set; }

        /// <summary>
        /// 最大运行并发，默认1，最大100
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxConcurrency")]
        public long? MaxConcurrency{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EvaluationMetric", this.EvaluationMetric);
            this.SetParamArraySimple(map, prefix + "SearchSpace.", this.SearchSpace);
            this.SetParamSimple(map, prefix + "MaxRuntimeMinutes", this.MaxRuntimeMinutes);
            this.SetParamSimple(map, prefix + "MaxRunCount", this.MaxRunCount);
            this.SetParamSimple(map, prefix + "MaxConcurrency", this.MaxConcurrency);
        }
    }
}

