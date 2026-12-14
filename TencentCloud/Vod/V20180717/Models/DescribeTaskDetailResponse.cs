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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class DescribeTaskDetailResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>任务类型，取值：<li>Procedure：视频处理任务；</li><li>EditMedia：视频编辑任务；</li><li>SplitMedia：视频拆条任务；</li><li>ComposeMedia：制作媒体文件任务；</li><li>WechatPublish：微信发布任务；</li><li>WechatMiniProgramPublish：微信小程序视频发布任务；</li><li>PullUpload：拉取上传媒体文件任务；</li><li>FastClipMedia：快速剪辑任务；</li><li>RemoveWatermarkTask：智能去除水印任务；</li><li>DescribeFileAttributesTask：获取文件属性任务；</li><li>RebuildMedia：音画质重生任务（不推荐使用）；</li><li>ReviewAudioVideo：音视频审核任务；</li><li>ExtractTraceWatermark：提取溯源水印任务；</li><li>ExtractCopyRightWatermark：提取版权水印任务；</li><li>QualityInspect：音画质检测任务；</li><li>QualityEnhance：音画质重生任务；</li><li>ComplexAdaptiveDynamicStreaming：复杂自适应码流任务；</li><li>ProcessMediaByMPS：MPS 视频处理任务；</li><li>AigcImageTask：AIGC 生图任务；</li><li>SceneAigcImageTask：场景化 AIGC 生图任务；</li><li>AigcVideoTask：AIGC 生视频任务；</li><li>AigcAudioTask：AIGC 生音频任务；</li><li>ImportMediaKnowledge：导入媒体知识任务。</li><li>SceneAigcVideoTask：场景化 AIGC 生视频任务；</li><li> ExtractBlindWatermark：提取数字水印任务。</li><li> ExtractBlindWatermark：提取数字水印任务。</li><li> CreateAigcAdvancedCustomElement：创建自定义主体任务</li><li>CreateAigcCustomVoice：创建自定义音色任务</li><li>CreateAigcSubject：创建主体任务</li><li>AigcVideoRedrawTask：AIGC 视频转绘任务</li><li>CreateAigcAudioClone：AIGC 声音复刻任务</li><li>DescribeAigcFaceInfoAsync：异步获取 AIGC 人脸信息任务</li><li>WandAsrTask：WAND 语音识别</li><li>AigcHunyuan3DTask：AIGC 混元 3D 任务</li><li>DesignVoiceAsync：音色设计</li><li>CloneVoiceAsync：音色克隆</li><li>TextToSpeechAsync：语音生成</li><li>VideoDubbingAsync：视频翻译配音</li><li>VideoDepthEstimation: 视频深度估计任务</li><li>VideoCharacterSwap: 视频人物重建任务</li><li>VideoFaceSwap: 视频形象重建任务</li></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public string TaskType{ get; set; }

        /// <summary>
        /// <p>任务状态，取值：</p><li>WAITING：等待中；</li><li>PROCESSING：处理中；</li><li>FINISH：已完成；</li><li>ABORTED：已终止。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>任务的创建时间，采用 <a href="https://cloud.tencent.com/document/product/266/11732#I">ISO 日期格式</a>。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>任务开始执行的时间，采用 <a href="https://cloud.tencent.com/document/product/266/11732#I">ISO 日期格式</a>。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BeginProcessTime")]
        public string BeginProcessTime{ get; set; }

        /// <summary>
        /// <p>任务执行完毕的时间，采用 <a href="https://cloud.tencent.com/document/product/266/11732#I">ISO 日期格式</a>。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FinishTime")]
        public string FinishTime{ get; set; }

        /// <summary>
        /// <p>视频处理任务信息，仅当 TaskType 为 Procedure，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcedureTask")]
        public ProcedureTask ProcedureTask{ get; set; }

        /// <summary>
        /// <p>视频编辑任务信息，仅当 TaskType 为 EditMedia，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EditMediaTask")]
        public EditMediaTask EditMediaTask{ get; set; }

        /// <summary>
        /// <p>微信发布任务信息，仅当 TaskType 为 WechatPublish，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WechatPublishTask")]
        public WechatPublishTask WechatPublishTask{ get; set; }

        /// <summary>
        /// <p>制作媒体文件任务信息，仅当 TaskType 为 ComposeMedia，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComposeMediaTask")]
        public ComposeMediaTask ComposeMediaTask{ get; set; }

        /// <summary>
        /// <p>视频拆条任务信息，仅当 TaskType 为 SplitMedia，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SplitMediaTask")]
        public SplitMediaTask SplitMediaTask{ get; set; }

        /// <summary>
        /// <p>微信小程序发布任务信息，仅当 TaskType 为 WechatMiniProgramPublish，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WechatMiniProgramPublishTask")]
        public WechatMiniProgramPublishTask WechatMiniProgramPublishTask{ get; set; }

        /// <summary>
        /// <p>拉取上传媒体文件任务信息，仅当 TaskType 为 PullUpload，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PullUploadTask")]
        public PullUploadTask PullUploadTask{ get; set; }

        /// <summary>
        /// <p>视频转码任务信息，仅当 TaskType 为 Transcode，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranscodeTask")]
        public TranscodeTask2017 TranscodeTask{ get; set; }

        /// <summary>
        /// <p>视频拼接任务信息，仅当 TaskType 为 Concat，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConcatTask")]
        public ConcatTask2017 ConcatTask{ get; set; }

        /// <summary>
        /// <p>视频剪辑任务信息，仅当 TaskType 为 Clip，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClipTask")]
        public ClipTask2017 ClipTask{ get; set; }

        /// <summary>
        /// <p>截取雪碧图任务信息，仅当 TaskType 为 ImageSprite，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateImageSpriteTask")]
        public CreateImageSpriteTask2017 CreateImageSpriteTask{ get; set; }

        /// <summary>
        /// <p>视频指定时间点截图任务信息，仅当 TaskType 为 SnapshotByTimeOffset，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotByTimeOffsetTask")]
        public SnapshotByTimeOffsetTask2017 SnapshotByTimeOffsetTask{ get; set; }

        /// <summary>
        /// <p>智能去除水印任务信息，仅当 TaskType 为 RemoveWatermark，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoveWatermarkTask")]
        public RemoveWatermarkTask RemoveWatermarkTask{ get; set; }

        /// <summary>
        /// <p>音画质重生任务信息，仅当 TaskType 为 RebuildMedia，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RebuildMediaTask")]
        public RebuildMediaTask RebuildMediaTask{ get; set; }

        /// <summary>
        /// <p>提取溯源水印任务信息，仅当 TaskType 为 ExtractTraceWatermark，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtractTraceWatermarkTask")]
        public ExtractTraceWatermarkTask ExtractTraceWatermarkTask{ get; set; }

        /// <summary>
        /// <p>提取版权水印任务信息，仅当 TaskType 为 ExtractCopyRightWatermark，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtractCopyRightWatermarkTask")]
        public ExtractCopyRightWatermarkTask ExtractCopyRightWatermarkTask{ get; set; }

        /// <summary>
        /// <p>音视频审核任务信息，仅当 TaskType 为 ReviewAudioVideo，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReviewAudioVideoTask")]
        public ReviewAudioVideoTask ReviewAudioVideoTask{ get; set; }

        /// <summary>
        /// <p>该字段已无效。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReduceMediaBitrateTask")]
        public ReduceMediaBitrateTask ReduceMediaBitrateTask{ get; set; }

        /// <summary>
        /// <p>获取文件属性任务信息，仅当 TaskType 为 DescribeFileAttributes，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DescribeFileAttributesTask")]
        public DescribeFileAttributesTask DescribeFileAttributesTask{ get; set; }

        /// <summary>
        /// <p>音画质检测任务信息，仅当 TaskType 为 QualityInspect 时该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QualityInspectTask")]
        public QualityInspectTask QualityInspectTask{ get; set; }

        /// <summary>
        /// <p>音画质重生任务信息，仅当 TaskType 为 QualityEnhance，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QualityEnhanceTask")]
        public QualityEnhanceTask QualityEnhanceTask{ get; set; }

        /// <summary>
        /// <p>复杂自适应码流任务信息，仅当 TaskType 为 ComplexAdaptiveDynamicStreaming，该字段有值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComplexAdaptiveDynamicStreamingTask")]
        public ComplexAdaptiveDynamicStreamingTask ComplexAdaptiveDynamicStreamingTask{ get; set; }

        /// <summary>
        /// <p>MPS 视频处理任务信息，仅当 TaskType 为 ProcessMediaByMPS，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessMediaByMPSTask")]
        public ProcessMediaByMPS ProcessMediaByMPSTask{ get; set; }

        /// <summary>
        /// <p>AIGC 生图任务信息，仅当 TaskType 为 AigcImageTask，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AigcImageTask")]
        public AigcImageTask AigcImageTask{ get; set; }

        /// <summary>
        /// <p>AIGC 生视频任务信息，仅当 TaskType 为 AigcVideoTask，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AigcVideoTask")]
        public AigcVideoTask AigcVideoTask{ get; set; }

        /// <summary>
        /// <p>媒体导入知识库任务信息，仅当 TaskType 为 ImportMediaKnowledge，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImportMediaKnowledge")]
        public ImportMediaKnowledgeTask ImportMediaKnowledge{ get; set; }

        /// <summary>
        /// <p>场景化 AIGC 生图任务信息，仅当 TaskType 为 SceneAigcImageTask，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneAigcImageTask")]
        public SceneAigcImageTask SceneAigcImageTask{ get; set; }

        /// <summary>
        /// <p>场景化 AIGC 生视频任务信息，仅当 TaskType 为 SceneAigcVideoTask，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneAigcVideoTask")]
        public SceneAigcVideoTask SceneAigcVideoTask{ get; set; }

        /// <summary>
        /// <p>图像异步处理任务信息，仅当 TaskType 为 ProcessImageAsync，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessImageAsyncTask")]
        public ProcessImageAsync ProcessImageAsyncTask{ get; set; }

        /// <summary>
        /// <p>提取数字水印任务信息，仅当 TaskType 为 ExtractBlindWatermark，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtractBlindWatermarkTask")]
        public ExtractBlindWatermarkTask ExtractBlindWatermarkTask{ get; set; }

        /// <summary>
        /// <p>创建自定义主体信息，仅当 TaskType 为 CreateAigcAdvancedCustomElement，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateAigcAdvancedCustomElementTask")]
        public CreateAigcAdvancedCustomElementTask CreateAigcAdvancedCustomElementTask{ get; set; }

        /// <summary>
        /// <p>创建自定义音色信息，仅当 TaskType 为 CreateAigcCustomVoice，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateAigcCustomVoiceTask")]
        public CreateAigcCustomVoiceTask CreateAigcCustomVoiceTask{ get; set; }

        /// <summary>
        /// <p>创建主体信息，仅当 TaskType 为 CreateAigcSubject，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateAigcSubjectTask")]
        public CreateAigcSubjectTask CreateAigcSubjectTask{ get; set; }

        /// <summary>
        /// <p>AIGC 视频转绘信息，仅当 TaskType 为 AigcVideoRedrawTask，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AigcVideoRedrawTask")]
        public AigcVideoRedrawTask AigcVideoRedrawTask{ get; set; }

        /// <summary>
        /// <p>AIGC音效信息，仅当 TaskType 为 AigcAudioTask，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AigcAudioTask")]
        public AigcAudioTask AigcAudioTask{ get; set; }

        /// <summary>
        /// <p>AIGC 声音复刻信息，仅当 TaskType 为 CreateAigcAudioClone，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateAigcAudioCloneTask")]
        public CreateAigcAudioCloneTask CreateAigcAudioCloneTask{ get; set; }

        /// <summary>
        /// <p>异步获取 AIGC 人脸信息，仅当 TaskType 为 DescribeAigcFaceInfoAsync，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DescribeAigcFaceInfoAsyncTask")]
        public DescribeAigcFaceInfoAsyncTask DescribeAigcFaceInfoAsyncTask{ get; set; }

        /// <summary>
        /// <p>混元 3D 任务，仅当 TaskType 为 AigcHunyuan3DTask，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AigcHunyuan3DTask")]
        public AigcHunyuan3DTask AigcHunyuan3DTask{ get; set; }

        /// <summary>
        /// <p>音色设计，仅当 TaskType 为 DesignVoiceAsync，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DesignVoiceAsyncTask")]
        public DesignVoiceAsyncTask DesignVoiceAsyncTask{ get; set; }

        /// <summary>
        /// <p>音色克隆，仅当 TaskType 为 CloneVoiceAsync，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloneVoiceAsyncTask")]
        public CloneVoiceAsyncTask CloneVoiceAsyncTask{ get; set; }

        /// <summary>
        /// <p>语音合成，仅当 TaskType 为 TextToSpeechAsync，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TextToSpeechAsyncTask")]
        public TextToSpeechAsyncTask TextToSpeechAsyncTask{ get; set; }

        /// <summary>
        /// <p>视频翻译配音，仅当 TaskType 为VideoDubbingAsync，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoDubbingAsyncTask")]
        public VideoDubbingAsyncTask VideoDubbingAsyncTask{ get; set; }

        /// <summary>
        /// <p>视频深度估算任务，仅当 TaskType 为VideoDepthEstimation，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoDepthEstimationTask")]
        public VideoDepthEstimationTask VideoDepthEstimationTask{ get; set; }

        /// <summary>
        /// <p>DNA查重任务，仅当TaskType为CreateDnaTask，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DNATask")]
        public DNATask DNATask{ get; set; }

        /// <summary>
        /// <p>异步按语义搜索媒体任务，仅当TaskType为SearchMediaBySemanticsAsync，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchMediaBySemanticsAsync")]
        public SearchMediaBySemanticsAsync SearchMediaBySemanticsAsync{ get; set; }

        /// <summary>
        /// <p>爆款复刻信息，仅当 TaskType 为 CloneViral 时，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloneViralTask")]
        public CloneViralTask CloneViralTask{ get; set; }

        /// <summary>
        /// <p>视频形象重建任务信息，仅当 TaskType 为 VideoFaceSwap 时，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoFaceSwapTask")]
        public VideoFaceSwap VideoFaceSwapTask{ get; set; }

        /// <summary>
        /// <p>视频人物重建任务信息，仅当 TaskType 为 VideoCharacterSwap 时，该字段有值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoCharacterSwapTask")]
        public VideoCharacterSwap VideoCharacterSwapTask{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskType", this.TaskType);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "BeginProcessTime", this.BeginProcessTime);
            this.SetParamSimple(map, prefix + "FinishTime", this.FinishTime);
            this.SetParamObj(map, prefix + "ProcedureTask.", this.ProcedureTask);
            this.SetParamObj(map, prefix + "EditMediaTask.", this.EditMediaTask);
            this.SetParamObj(map, prefix + "WechatPublishTask.", this.WechatPublishTask);
            this.SetParamObj(map, prefix + "ComposeMediaTask.", this.ComposeMediaTask);
            this.SetParamObj(map, prefix + "SplitMediaTask.", this.SplitMediaTask);
            this.SetParamObj(map, prefix + "WechatMiniProgramPublishTask.", this.WechatMiniProgramPublishTask);
            this.SetParamObj(map, prefix + "PullUploadTask.", this.PullUploadTask);
            this.SetParamObj(map, prefix + "TranscodeTask.", this.TranscodeTask);
            this.SetParamObj(map, prefix + "ConcatTask.", this.ConcatTask);
            this.SetParamObj(map, prefix + "ClipTask.", this.ClipTask);
            this.SetParamObj(map, prefix + "CreateImageSpriteTask.", this.CreateImageSpriteTask);
            this.SetParamObj(map, prefix + "SnapshotByTimeOffsetTask.", this.SnapshotByTimeOffsetTask);
            this.SetParamObj(map, prefix + "RemoveWatermarkTask.", this.RemoveWatermarkTask);
            this.SetParamObj(map, prefix + "RebuildMediaTask.", this.RebuildMediaTask);
            this.SetParamObj(map, prefix + "ExtractTraceWatermarkTask.", this.ExtractTraceWatermarkTask);
            this.SetParamObj(map, prefix + "ExtractCopyRightWatermarkTask.", this.ExtractCopyRightWatermarkTask);
            this.SetParamObj(map, prefix + "ReviewAudioVideoTask.", this.ReviewAudioVideoTask);
            this.SetParamObj(map, prefix + "ReduceMediaBitrateTask.", this.ReduceMediaBitrateTask);
            this.SetParamObj(map, prefix + "DescribeFileAttributesTask.", this.DescribeFileAttributesTask);
            this.SetParamObj(map, prefix + "QualityInspectTask.", this.QualityInspectTask);
            this.SetParamObj(map, prefix + "QualityEnhanceTask.", this.QualityEnhanceTask);
            this.SetParamObj(map, prefix + "ComplexAdaptiveDynamicStreamingTask.", this.ComplexAdaptiveDynamicStreamingTask);
            this.SetParamObj(map, prefix + "ProcessMediaByMPSTask.", this.ProcessMediaByMPSTask);
            this.SetParamObj(map, prefix + "AigcImageTask.", this.AigcImageTask);
            this.SetParamObj(map, prefix + "AigcVideoTask.", this.AigcVideoTask);
            this.SetParamObj(map, prefix + "ImportMediaKnowledge.", this.ImportMediaKnowledge);
            this.SetParamObj(map, prefix + "SceneAigcImageTask.", this.SceneAigcImageTask);
            this.SetParamObj(map, prefix + "SceneAigcVideoTask.", this.SceneAigcVideoTask);
            this.SetParamObj(map, prefix + "ProcessImageAsyncTask.", this.ProcessImageAsyncTask);
            this.SetParamObj(map, prefix + "ExtractBlindWatermarkTask.", this.ExtractBlindWatermarkTask);
            this.SetParamObj(map, prefix + "CreateAigcAdvancedCustomElementTask.", this.CreateAigcAdvancedCustomElementTask);
            this.SetParamObj(map, prefix + "CreateAigcCustomVoiceTask.", this.CreateAigcCustomVoiceTask);
            this.SetParamObj(map, prefix + "CreateAigcSubjectTask.", this.CreateAigcSubjectTask);
            this.SetParamObj(map, prefix + "AigcVideoRedrawTask.", this.AigcVideoRedrawTask);
            this.SetParamObj(map, prefix + "AigcAudioTask.", this.AigcAudioTask);
            this.SetParamObj(map, prefix + "CreateAigcAudioCloneTask.", this.CreateAigcAudioCloneTask);
            this.SetParamObj(map, prefix + "DescribeAigcFaceInfoAsyncTask.", this.DescribeAigcFaceInfoAsyncTask);
            this.SetParamObj(map, prefix + "AigcHunyuan3DTask.", this.AigcHunyuan3DTask);
            this.SetParamObj(map, prefix + "DesignVoiceAsyncTask.", this.DesignVoiceAsyncTask);
            this.SetParamObj(map, prefix + "CloneVoiceAsyncTask.", this.CloneVoiceAsyncTask);
            this.SetParamObj(map, prefix + "TextToSpeechAsyncTask.", this.TextToSpeechAsyncTask);
            this.SetParamObj(map, prefix + "VideoDubbingAsyncTask.", this.VideoDubbingAsyncTask);
            this.SetParamObj(map, prefix + "VideoDepthEstimationTask.", this.VideoDepthEstimationTask);
            this.SetParamObj(map, prefix + "DNATask.", this.DNATask);
            this.SetParamObj(map, prefix + "SearchMediaBySemanticsAsync.", this.SearchMediaBySemanticsAsync);
            this.SetParamObj(map, prefix + "CloneViralTask.", this.CloneViralTask);
            this.SetParamObj(map, prefix + "VideoFaceSwapTask.", this.VideoFaceSwapTask);
            this.SetParamObj(map, prefix + "VideoCharacterSwapTask.", this.VideoCharacterSwapTask);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

