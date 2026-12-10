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

namespace TencentCloud.Apm.V20210622.Models
{
    using System.Collections.Generic;

    public class ModifyApmInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>业务系统 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>业务系统名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Tag 列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public ApmTag[] Tags{ get; set; }

        /// <summary>
        /// <p>业务系统描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Trace 数据保存时长（单位：天）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TraceDuration")]
        public long? TraceDuration{ get; set; }

        /// <summary>
        /// <p>是否开启计费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenBilling")]
        public bool? OpenBilling{ get; set; }

        /// <summary>
        /// <p>业务系统上报额度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpanDailyCounters")]
        public ulong? SpanDailyCounters{ get; set; }

        /// <summary>
        /// <p>错误率警示线，当应用的平均错误率超出该阈值时，系统会给出异常提示。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrRateThreshold")]
        public long? ErrRateThreshold{ get; set; }

        /// <summary>
        /// <p>采样率（单位：%）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SampleRate")]
        public long? SampleRate{ get; set; }

        /// <summary>
        /// <p>是否开启错误采样（0=关, 1=开）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorSample")]
        public long? ErrorSample{ get; set; }

        /// <summary>
        /// <p>采样慢调用保存阈值（单位：ms）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SlowRequestSavedThreshold")]
        public long? SlowRequestSavedThreshold{ get; set; }

        /// <summary>
        /// <p>是否开启日志功能（0=关, 1=开）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsRelatedLog")]
        public long? IsRelatedLog{ get; set; }

        /// <summary>
        /// <p>日志地域，开启日志功能后才会生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogRegion")]
        public string LogRegion{ get; set; }

        /// <summary>
        /// <p>CLS 日志主题 ID，开启日志功能后才会生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogTopicID")]
        public string LogTopicID{ get; set; }

        /// <summary>
        /// <p>日志集，开启日志功能后才会生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogSet")]
        public string LogSet{ get; set; }

        /// <summary>
        /// <p>日志源，开启日志功能后才会生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogSource")]
        public string LogSource{ get; set; }

        /// <summary>
        /// <p>用户自定义展示标签列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomShowTags")]
        public string[] CustomShowTags{ get; set; }

        /// <summary>
        /// <p>修改计费模式（1为预付费，0为按量付费）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public long? PayMode{ get; set; }

        /// <summary>
        /// <p>响应时间警示线</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseDurationWarningThreshold")]
        public long? ResponseDurationWarningThreshold{ get; set; }

        /// <summary>
        /// <p>是否免费（0=付费版；1=TSF 受限免费版；2=免费版），默认0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Free")]
        public long? Free{ get; set; }

        /// <summary>
        /// <p>是否关联 Dashboard（0=关,1=开）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsRelatedDashboard")]
        public long? IsRelatedDashboard{ get; set; }

        /// <summary>
        /// <p>关联的 Dashboard ID，开启关联 Dashboard 后才会生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DashboardTopicID")]
        public string DashboardTopicID{ get; set; }

        /// <summary>
        /// <p>是否开启 SQL 注入检测（0=关,1=开）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSqlInjectionAnalysis")]
        public long? IsSqlInjectionAnalysis{ get; set; }

        /// <summary>
        /// <p>是否开启组件漏洞检测（0=关,1=开）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsInstrumentationVulnerabilityScan")]
        public long? IsInstrumentationVulnerabilityScan{ get; set; }

        /// <summary>
        /// <p>是否开启远程命令攻击检测</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsRemoteCommandExecutionAnalysis")]
        public long? IsRemoteCommandExecutionAnalysis{ get; set; }

        /// <summary>
        /// <p>是否开启内存马检测</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsMemoryHijackingAnalysis")]
        public long? IsMemoryHijackingAnalysis{ get; set; }

        /// <summary>
        /// <p>CLS索引类型(0=全文索引，1=键值索引)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogIndexType")]
        public long? LogIndexType{ get; set; }

        /// <summary>
        /// <p>traceId的索引key: 当CLS索引类型为键值索引时生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogTraceIdKey")]
        public string LogTraceIdKey{ get; set; }

        /// <summary>
        /// <p>是否开启删除任意文件检测（0-关闭，1-开启）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDeleteAnyFileAnalysis")]
        public long? IsDeleteAnyFileAnalysis{ get; set; }

        /// <summary>
        /// <p>是否开启读取任意文件检测（0-关闭，1-开启）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsReadAnyFileAnalysis")]
        public long? IsReadAnyFileAnalysis{ get; set; }

        /// <summary>
        /// <p>是否开启上传任意文件检测（0-关闭，1-开启）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsUploadAnyFileAnalysis")]
        public long? IsUploadAnyFileAnalysis{ get; set; }

        /// <summary>
        /// <p>是否开启包含任意文件检测（0-关闭，1-开启）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsIncludeAnyFileAnalysis")]
        public long? IsIncludeAnyFileAnalysis{ get; set; }

        /// <summary>
        /// <p>是否开启目录遍历检测（0-关闭，1-开启）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDirectoryTraversalAnalysis")]
        public long? IsDirectoryTraversalAnalysis{ get; set; }

        /// <summary>
        /// <p>是否开启模板引擎注入检测（0-关闭，1-开启）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsTemplateEngineInjectionAnalysis")]
        public long? IsTemplateEngineInjectionAnalysis{ get; set; }

        /// <summary>
        /// <p>是否开启脚本引擎注入检测（0-关闭，1-开启）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsScriptEngineInjectionAnalysis")]
        public long? IsScriptEngineInjectionAnalysis{ get; set; }

        /// <summary>
        /// <p>是否开启表达式注入检测（0-关闭，1-开启）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsExpressionInjectionAnalysis")]
        public long? IsExpressionInjectionAnalysis{ get; set; }

        /// <summary>
        /// <p>是否开启JNDI注入检测（0-关闭，1-开启）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsJNDIInjectionAnalysis")]
        public long? IsJNDIInjectionAnalysis{ get; set; }

        /// <summary>
        /// <p>是否开启JNI注入检测（0-关闭，1-开启）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsJNIInjectionAnalysis")]
        public long? IsJNIInjectionAnalysis{ get; set; }

        /// <summary>
        /// <p>是否开启Webshell后门检测（0-关闭，1-开启）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsWebshellBackdoorAnalysis")]
        public long? IsWebshellBackdoorAnalysis{ get; set; }

        /// <summary>
        /// <p>是否开启反序列化检测（0-关闭，1-开启）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDeserializationAnalysis")]
        public long? IsDeserializationAnalysis{ get; set; }

        /// <summary>
        /// <p>URL长分段收敛阈值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UrlLongSegmentThreshold")]
        public long? UrlLongSegmentThreshold{ get; set; }

        /// <summary>
        /// <p>URL数字分段收敛阈值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UrlNumberSegmentThreshold")]
        public long? UrlNumberSegmentThreshold{ get; set; }

        /// <summary>
        /// <p>spanId的索引key: 当CLS索引类型为键值索引时生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogSpanIdKey")]
        public string LogSpanIdKey{ get; set; }

        /// <summary>
        /// <p>是否开启探针头采样</p><p>（受限）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableHeadSampler")]
        public bool? EnableHeadSampler{ get; set; }

        /// <summary>
        /// <p>头采类型</p><p>枚举值：</p><ul><li>parentbased_traceidratio： 默认</li></ul><p>（受限）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeadSamplerType")]
        public string HeadSamplerType{ get; set; }

        /// <summary>
        /// <p>头采采样率</p><p>取值范围：[0, 100]</p><p>（受限）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeadSamplerArg")]
        public long? HeadSamplerArg{ get; set; }

        /// <summary>
        /// <p>是否禁用 AI 能力</p><p>单位：无</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableAiAbility")]
        public long? DisableAiAbility{ get; set; }

        /// <summary>
        /// <p>是否为跨账号</p><p>枚举值：</p><ul><li>0： 否</li><li>1： 是</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossAccountStatus")]
        public long? CrossAccountStatus{ get; set; }

        /// <summary>
        /// <p>跨账号关联ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossAccountPeerId")]
        public string CrossAccountPeerId{ get; set; }

        /// <summary>
        /// <p>是否开启Token 展示安全保护</p><p>单位：0：不开启，1：开启</p><p>默认值：0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TokenDisplayProtection")]
        public long? TokenDisplayProtection{ get; set; }

        /// <summary>
        /// <p>自定义 Span 状态配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpanStatusConfig")]
        public SpanStatusConfig SpanStatusConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "TraceDuration", this.TraceDuration);
            this.SetParamSimple(map, prefix + "OpenBilling", this.OpenBilling);
            this.SetParamSimple(map, prefix + "SpanDailyCounters", this.SpanDailyCounters);
            this.SetParamSimple(map, prefix + "ErrRateThreshold", this.ErrRateThreshold);
            this.SetParamSimple(map, prefix + "SampleRate", this.SampleRate);
            this.SetParamSimple(map, prefix + "ErrorSample", this.ErrorSample);
            this.SetParamSimple(map, prefix + "SlowRequestSavedThreshold", this.SlowRequestSavedThreshold);
            this.SetParamSimple(map, prefix + "IsRelatedLog", this.IsRelatedLog);
            this.SetParamSimple(map, prefix + "LogRegion", this.LogRegion);
            this.SetParamSimple(map, prefix + "LogTopicID", this.LogTopicID);
            this.SetParamSimple(map, prefix + "LogSet", this.LogSet);
            this.SetParamSimple(map, prefix + "LogSource", this.LogSource);
            this.SetParamArraySimple(map, prefix + "CustomShowTags.", this.CustomShowTags);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "ResponseDurationWarningThreshold", this.ResponseDurationWarningThreshold);
            this.SetParamSimple(map, prefix + "Free", this.Free);
            this.SetParamSimple(map, prefix + "IsRelatedDashboard", this.IsRelatedDashboard);
            this.SetParamSimple(map, prefix + "DashboardTopicID", this.DashboardTopicID);
            this.SetParamSimple(map, prefix + "IsSqlInjectionAnalysis", this.IsSqlInjectionAnalysis);
            this.SetParamSimple(map, prefix + "IsInstrumentationVulnerabilityScan", this.IsInstrumentationVulnerabilityScan);
            this.SetParamSimple(map, prefix + "IsRemoteCommandExecutionAnalysis", this.IsRemoteCommandExecutionAnalysis);
            this.SetParamSimple(map, prefix + "IsMemoryHijackingAnalysis", this.IsMemoryHijackingAnalysis);
            this.SetParamSimple(map, prefix + "LogIndexType", this.LogIndexType);
            this.SetParamSimple(map, prefix + "LogTraceIdKey", this.LogTraceIdKey);
            this.SetParamSimple(map, prefix + "IsDeleteAnyFileAnalysis", this.IsDeleteAnyFileAnalysis);
            this.SetParamSimple(map, prefix + "IsReadAnyFileAnalysis", this.IsReadAnyFileAnalysis);
            this.SetParamSimple(map, prefix + "IsUploadAnyFileAnalysis", this.IsUploadAnyFileAnalysis);
            this.SetParamSimple(map, prefix + "IsIncludeAnyFileAnalysis", this.IsIncludeAnyFileAnalysis);
            this.SetParamSimple(map, prefix + "IsDirectoryTraversalAnalysis", this.IsDirectoryTraversalAnalysis);
            this.SetParamSimple(map, prefix + "IsTemplateEngineInjectionAnalysis", this.IsTemplateEngineInjectionAnalysis);
            this.SetParamSimple(map, prefix + "IsScriptEngineInjectionAnalysis", this.IsScriptEngineInjectionAnalysis);
            this.SetParamSimple(map, prefix + "IsExpressionInjectionAnalysis", this.IsExpressionInjectionAnalysis);
            this.SetParamSimple(map, prefix + "IsJNDIInjectionAnalysis", this.IsJNDIInjectionAnalysis);
            this.SetParamSimple(map, prefix + "IsJNIInjectionAnalysis", this.IsJNIInjectionAnalysis);
            this.SetParamSimple(map, prefix + "IsWebshellBackdoorAnalysis", this.IsWebshellBackdoorAnalysis);
            this.SetParamSimple(map, prefix + "IsDeserializationAnalysis", this.IsDeserializationAnalysis);
            this.SetParamSimple(map, prefix + "UrlLongSegmentThreshold", this.UrlLongSegmentThreshold);
            this.SetParamSimple(map, prefix + "UrlNumberSegmentThreshold", this.UrlNumberSegmentThreshold);
            this.SetParamSimple(map, prefix + "LogSpanIdKey", this.LogSpanIdKey);
            this.SetParamSimple(map, prefix + "EnableHeadSampler", this.EnableHeadSampler);
            this.SetParamSimple(map, prefix + "HeadSamplerType", this.HeadSamplerType);
            this.SetParamSimple(map, prefix + "HeadSamplerArg", this.HeadSamplerArg);
            this.SetParamSimple(map, prefix + "DisableAiAbility", this.DisableAiAbility);
            this.SetParamSimple(map, prefix + "CrossAccountStatus", this.CrossAccountStatus);
            this.SetParamSimple(map, prefix + "CrossAccountPeerId", this.CrossAccountPeerId);
            this.SetParamSimple(map, prefix + "TokenDisplayProtection", this.TokenDisplayProtection);
            this.SetParamObj(map, prefix + "SpanStatusConfig.", this.SpanStatusConfig);
        }
    }
}

